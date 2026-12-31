using BepInEx.Configuration;
using UnityEngine;
using HarmonyLib;

namespace ER2PersonalModpack.QoL;

internal static class Redeploy
{
    internal const string Caption = "Leave current squad and redeploy";
    static ConfigEntry<bool>? enabled;
    static bool visible;
    static PlayerGUI? committed;
    static float retryAt;
    static int errors;

    internal static void Configure(ConfigFile config)
    {
        Stop();
        enabled = config.Bind("05 - Respawn", "ShowRedeployButton", true,
            new ConfigDescription("Show a button to return to squad and vehicle selection instead of taking over a surviving squad member. Applies immediately.", null, "REDUX: LIVE"));
    }

    internal static void Stop()
    {
        enabled = null;
        committed = null;
        visible = false;
        retryAt = 0;
        errors = 0;
        style = null;
    }

    internal static void Install(Harmony harmony)
    {
        try
        {
            harmony.Patch(AccessTools.Method(typeof(SquadSoldierLabel), "BeginSpawnOnUnit"),
                new HarmonyMethod(typeof(Redeploy), nameof(BeginMemberSpawn)));
        }
        catch (Exception ex) { Plugin.Logger.LogWarning("[Redeploy] Using respawn state checks only. " + ex.Message); }
    }

    // Observe the local selection without intercepting the game's spawn or its arguments.
    internal static void BeginMemberSpawn()
    {
        try
        {
            if (enabled == null || (!visible && !RespawnPanel.InRespawningView && !PlayerGUI.IsSelectingSquad())) return;
            Commit(PlayerGUI.instance, "member selected");
        }
        catch (Exception ex) { Failure(ex); }
    }

    static void Commit(PlayerGUI gui, string reason)
    {
        visible = false;
        if (gui == null || committed == gui) return;
        committed = gui;
        Plugin.Logger.LogInfo("[Redeploy] Hidden until live control: " + reason);
    }

    // InRespawningView also covers the camera flight AFTER selection. Once a choice
    // has been made, neither a stale view flag nor a config reload may reopen it.
    static bool Eligible()
    {
        if (enabled == null) return false;
        bool members = RespawnPanel.InRespawningView;
        bool selecting = PlayerGUI.IsSelectingSquad();
        bool deployment = RespawnPanel.GUIenabled;
        if (!members && !selecting && !deployment && committed == null) return false;
        var gui = PlayerGUI.instance;
        if (committed != gui) committed = null;
        var controller = PlayerController.currentController;
        var soldier = controller == null ? null : controller.ControlledCharacter;
        if (soldier != null && soldier.IsAlive)
        {
            committed = null;
            return false;
        }
        if (gui == null || committed != null) return false;
        // The regular picker can also be reached directly after a squad wipe.
        if (deployment && !members && !selecting && !RespawnPanel.IsFactionSelectionOpen)
        {
            Commit(gui, "regular deployment");
            return false;
        }
        if (!members && !selecting) return false;
        if (SquadSoldierLabel.pendingSpawnSoldier != null)
        {
            Commit(gui, "pending member spawn");
            return false;
        }
        return enabled.Value && !deployment && !Pause.IsPaused() &&
            !RespawnPanel.IsFactionSelectionOpen && !PlayerController.InRespawnCameraTransition();
    }

    static void Failure(Exception ex)
    {
        visible = false;
        retryAt = Time.unscaledTime + 2f;
        if (++errors <= 3) Plugin.Logger.LogWarning("[Redeploy] " + ex.Message);
    }

    internal static void Tick(float now)
    {
        try
        {
            if (now < retryAt) return;
            bool show = Eligible();
            if (show && !visible)
                Plugin.Logger.LogInfo($"[Redeploy] Button shown. members={RespawnPanel.InRespawningView} selecting={PlayerGUI.IsSelectingSquad()} panel={RespawnPanel.GUIenabled}");
            visible = show;
        }
        catch (Exception ex) { Failure(ex); }
    }

    internal static void Press()
    {
        if (!visible || !Eligible()) return;
        Commit(PlayerGUI.instance, "redeploy selected");
        Plugin.Logger.LogInfo("[Redeploy] Requesting native squad selection.");
        PlayerGUI.instance.RespawnNewSquad();
    }

    static GUIStyle? style;
    internal static void Draw()
    {
        if (!visible) return;
        try
        {
            // Selection can change after Update but before this frame's IMGUI pass.
            if (!Eligible()) { visible = false; return; }
            float scale = Math.Min(Screen.width / 400f, Math.Clamp(Screen.height / 1080f, .75f, 2f));
            var area = new Rect((Screen.width - 348 * scale) / 2f, Screen.height - 110 * scale, 348 * scale, 44 * scale);
            var prior = GUI.color;
            var content = GUI.contentColor;
            int depth = GUI.depth;
            bool pressed;
            try
            {
                GUI.depth = -100;
                style ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, wordWrap = false };
                style.fontSize = (int)Math.Round(16 * scale);
                bool hover = area.Contains(Event.current.mousePosition);
                var accent = new Color(1f, .84f, .49f, 1f);
                GUI.color = hover ? new Color(.26f,.23f,.16f,.98f) : new Color(.065f,.09f,.10f,.94f);
                GUI.DrawTexture(area, Texture2D.whiteTexture);
                GUI.color = accent;
                GUI.DrawTexture(new Rect(area.x, area.y, area.width, 2 * scale), Texture2D.whiteTexture);
                GUI.color = GUI.contentColor = Color.white;
                style.normal.textColor = style.hover.textColor = style.active.textColor = hover ? accent : Color.white;
                pressed = GUI.Button(area, Caption, style);
            }
            finally { GUI.depth = depth; GUI.color = prior; GUI.contentColor = content; }
            if (pressed) Press();
        }
        catch (Exception ex) { Failure(ex); }
    }
}
