using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MapPropManager;
using UnityEngine;

namespace ER2RockTraversal;

internal static class StreamedProps
{
	private static Harmony? harmony;

	private static Runner? runner;

	private static bool warned;

	private static PropertyInfo? completedCount;

	internal static bool EventsReady;

	internal static bool PassHookReady;

	private static IntPtr completedMap;

	private static int mapCount;

	private static int completedFrame;

	internal static int NativePasses;

	internal static void Initialize(Runner value)
	{
		runner = value;
		warned = false;
		EventsReady = false;
		harmony = new Harmony("local.er2.rocktraversal.mapprops");
		try
		{
			MethodInfo original = PropHook.Resolve(typeof(MapPropReference),typeof(DestructibleManager),Plugin.Info) ?? throw new MissingMethodException("MapPropReference.FinalizeInstantiation");
			if (harmony.Patch(original, null, new HarmonyMethod(typeof(StreamedProps), "AfterInstantiation")) == null)
                throw new InvalidOperationException("Hook registration failed");
            Plugin.Info("Map-prop hook registered: " + original.Name + ". Waiting for first event.");
		}
		catch (Exception ex)
		{
			Plugin.Warn("Map-prop event unavailable; incremental fallback retained: " + ex.Message);
		}
		try
		{
			Type type = typeof(MapPropDatabase).GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic).Single((Type t) => t.Name.StartsWith("_ProcessMapProps_d__", StringComparison.Ordinal));
			completedCount = type.GetProperty("_count_5__4") ?? throw new MissingMemberException("Map-prop pass count");
			if (completedCount.PropertyType != typeof(int))
			{
				throw new InvalidOperationException("Map-prop pass layout changed");
			}
			harmony.Patch(type.GetMethod("MoveNext"), null, new HarmonyMethod(typeof(StreamedProps), "AfterNativePass"));
			PassHookReady = true;
		}
		catch (Exception ex2)
		{
			Plugin.Warn("Map-prop pass observer unavailable; preload will drain known objects only: " + ex2.Message);
		}
	}

	private static void AfterInstantiation(MapPropReference __instance)
	{
		try
		{
			if (Plugin.Enabled)
			{
				if (runner == null || __instance == null) return;
                runner.QueueMapProp(__instance);
                if (!EventsReady && !warned)
                {
                    EventsReady = true;
                    Plugin.Info("Map-prop event confirmed. Incremental scans remain enabled.");
                }
			}
		}
		catch (Exception ex)
		{
			if (!warned)
			{
				warned = true;
				EventsReady = false;
				Plugin.Warn("Map-prop notification skipped: " + ex.Message);
			}
		}
	}

	private static void AfterNativePass(object __instance, bool __result)
	{
		if (__result || !PassHookReady || !Plugin.Enabled)
		{
			return;
		}
		try
		{
			PropsInstancesManager map = MapPropDatabase.map;
			if (map != null)
			{
				if (completedCount?.GetValue(__instance) is not int count)
					throw new InvalidOperationException("Missing map pass counter");
				completedMap = map.Pointer;
				mapCount = count;
				NativePasses++;
				completedFrame = Time.frameCount;
			}
		}
		catch (Exception ex)
		{
			PassHookReady = false;
			Plugin.Warn("Map-prop pass observer disabled: " + ex.Message);
		}
	}

	internal static bool PassFinished(IntPtr map, int count, int since)
	{
		if (completedMap == map && mapCount >= count)
		{
			return completedFrame >= since;
		}
		return false;
	}

	internal static void Shutdown()
	{
		harmony?.UnpatchSelf();
		harmony = null;
		runner = null;
		EventsReady = (PassHookReady = false);
		completedMap = IntPtr.Zero;
		mapCount = (NativePasses = 0);
	}
}
