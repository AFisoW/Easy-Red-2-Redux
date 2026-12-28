using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ER2RockTraversal;

internal static class CampaignPreload
{
	private static Harmony? harmony;

	private static Runner? runner;

	private static PropertyInfo state;

	private static PropertyInfo current;

	private static PropertyInfo holder;

	private static IEnumerator<int>? work;

	private static BattleManager? owner;

	private static object? iterator;

	private static IntPtr completedOwner;

	private static int sceneHandle;

	private static int completedScene;

	private static int firstFrame;

	private static long began;

	private static bool pending;

	internal static void Initialize(Runner value)
	{
		runner = value;
		harmony = new Harmony("local.er2.rocktraversal.preload");
		try
		{
			Type[] array = (from t in typeof(BattleManager).GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic)
				where t.Name.StartsWith("_WaitServerConnectionAndStartGame_d__", StringComparison.Ordinal) && t.GetMethod("MoveNext")?.ReturnType == typeof(bool)
				select t).ToArray();
			if (array.Length != 1)
			{
				throw new InvalidOperationException("Mission-start iterator contract changed");
			}
			Type type = array[0];
			state = type.GetProperty("__1__state") ?? throw new MissingMemberException(type.FullName, "state");
			current = type.GetProperty("__2__current") ?? throw new MissingMemberException(type.FullName, "current");
			holder = type.GetProperties().Single((PropertyInfo p) => p.PropertyType == typeof(BattleManager));
			if (state.PropertyType != typeof(int) || !current.CanWrite)
			{
				throw new InvalidOperationException("Unexpected mission-start iterator layout");
			}
			harmony.Patch(type.GetMethod("MoveNext"), new HarmonyMethod(typeof(CampaignPreload), "BeforeMissionStep"));
		}
		catch (Exception ex)
		{
			harmony.UnpatchSelf();
			Plugin.Warn("Rock preload unavailable; local incremental fallback retained: " + ex.Message);
		}
	}

	private static bool BeforeMissionStep(object __instance, ref bool __result)
	{
		try
		{
			if (runner == null || !Plugin.Enabled)
			{
				return true;
			}
			BattleManager battleManager = holder.GetValue(__instance) as BattleManager;
			if (battleManager == null)
			{
				return true;
			}
			Scene scene = battleManager.gameObject.scene;
			if (!scene.isLoaded || scene.name == LoadingScreen2.Scene_MainMenu || scene.name == LoadingScreen2.Scene_Loading || scene.name == LoadingScreen2.Scene_MapEditor)
			{
				return true;
			}
			if (completedOwner == battleManager.Pointer && completedScene == scene.handle)
			{
				return true;
			}
			object value = state.GetValue(__instance);
			if (!(value is int) || (int)value != 0)
			{
				return true;
			}
			if (!pending || owner == null || owner.Pointer != battleManager.Pointer || sceneHandle != scene.handle)
			{
				Cancel();
				owner = battleManager;
				iterator = __instance;
				sceneHandle = scene.handle;
				firstFrame = Time.frameCount;
				began = Stopwatch.GetTimestamp();
				pending = true;
			}
			else if (iterator is not Il2CppObjectBase step || step.Pointer != ((Il2CppObjectBase)__instance).Pointer)
			{
				return true;
			}
			current.SetValue(__instance, null);
			if (Time.frameCount == firstFrame)
			{
				__result = true;
				return false;
			}
			if ((double)(Stopwatch.GetTimestamp() - began) / (double)Stopwatch.Frequency > 15.0)
			{
				Plugin.Warn("Rock preload time limit reached; incremental local fallback retained.");
				Complete(battleManager, scene.handle);
				return true;
			}
			if (work == null)
			{
				work = runner.PreloadScene(scene);
			}
			long timestamp = Stopwatch.GetTimestamp();
			for (int i = 0; i < 256; i++)
			{
				if (!work.MoveNext())
				{
					Complete(battleManager, scene.handle);
					return true;
				}
				if (work.Current == 1 || (double)(Stopwatch.GetTimestamp() - timestamp) * 1000.0 / (double)Stopwatch.Frequency >= 2.0)
				{
					break;
				}
			}
			__result = true;
			return false;
		}
		catch (Exception ex)
		{
			if (owner != null)
			{
				completedOwner = owner.Pointer;
				completedScene = sceneHandle;
			}
			Cancel();
			Plugin.Warn("Rock preload deferred; local fallback retained: " + ex.Message);
			return true;
		}
	}

	private static void Complete(BattleManager battle, int scene)
	{
		completedOwner = battle.Pointer;
		completedScene = scene;
		Cancel();
	}

	internal static void CheckLifetime()
	{
		if (pending && (owner == null || !owner.gameObject.activeInHierarchy || !Plugin.Enabled || owner.gameObject.scene.handle != sceneHandle || !owner.gameObject.scene.isLoaded))
		{
			Cancel();
		}
	}

	private static void Cancel()
	{
		IEnumerator<int> enumerator = work;
		work = null;
		pending = false;
		owner = null;
		iterator = null;
		try
		{
			enumerator?.Dispose();
		}
		catch (Exception ex)
		{
			Plugin.Warn("Rock preload cleanup: " + ex.Message);
		}
	}

	internal static void Shutdown()
	{
		Cancel();
		harmony?.UnpatchSelf();
		harmony = null;
		runner = null;
		completedOwner = IntPtr.Zero;
		completedScene = 0;
	}
}
