using HarmonyLib;
using UnityEngine;

namespace HonestInstantBuild
{
    /// <summary>
    /// Holds back the rocket screen's "Change module" button on a module whose interior the game is
    /// still making.
    ///
    /// A habitat module makes its interior world in steps that run with the simulation
    /// (<c>ClusterManager.CreateRocketInteriorWorld</c>, then the template stamp's callback
    /// <c>ClustercraftExteriorDoor.PairWithInteriorDoor</c>). Without this mod a habitat is finished by a
    /// duplicant while time runs, so the interior is always complete before anyone can touch it. With
    /// it, a habitat is finished the moment it is ordered, even while paused. The game's own
    /// <c>ReorderableBuilding.ConvertModule</c> destroys the old module at once, so changing a habitat
    /// in that window destroyed its interior mid-stamp, and the game then threw on every tick (found by
    /// the release gate, 2026-12-06). The button comes back by itself: the game refreshes it once the
    /// interior is paired.
    /// </summary>
    internal static class InteriorGuard
    {
        /// <summary>True while a module's interior is still being made.</summary>
        /// <param name="module">The rocket module.</param>
        /// <returns>True when the module has an interior door that is not yet paired with its inside.</returns>
        internal static bool InteriorPending(ReorderableBuilding module)
        {
            if (module == null) return false;
            ClustercraftExteriorDoor hatch = module.GetComponent<ClustercraftExteriorDoor>();
            return hatch != null && !hatch.HasTargetWorld();
        }

        /// <summary>True when finishing this building makes a rocket interior (a cabin module).</summary>
        /// <param name="def">The building being ordered.</param>
        /// <returns>True when its finished form carries a door to an interior world.</returns>
        internal static bool MakesInterior(BuildingDef def) =>
            def != null && def.BuildingComplete != null && def.BuildingComplete.GetComponent<ClustercraftExteriorDoor>() != null;

        /// <summary>
        /// True when the map still has room for one more rocket interior. The same test the game makes when
        /// it creates one (<c>Grid.GetFreeGridSpace</c>: <c>BestFit.GetGridOffset</c> over every world, the
        /// map only as wide and tall as it is), without its side effect of resizing the simulation. The game's
        /// own order screen only counts cabins (<c>NoFreeRocketInterior</c>, at most 16), so on a small map
        /// the space runs out first; a cabin finished then has no interior, and selecting it throws
        /// (<c>ConditionHasControlStation</c>; GitHub issue 1, 2026-12-11).
        /// </summary>
        /// <remarks>
        /// Game build 27244950 (2026-12-10) holds a removed cabin's space until its removal finishes
        /// (<c>ClusterManager.PendingRocketInteriorDestructions</c>) and added that list to
        /// <c>GetGridOffset</c>; earlier builds have the three-argument form. The call is found by
        /// reflection so one DLL works on both; with neither form found it says "room", the game's own
        /// behaviour.
        /// </remarks>
        /// <returns>True when an interior of the game's size still fits.</returns>
        internal static bool RoomForInterior()
        {
            Vector2I size = TUNING.ROCKETRY.ROCKET_INTERIOR_SIZE;
            object[] args;
            if (GridOffsetNew != null)
            {
                object pending = AccessTools.Property(typeof(ClusterManager), "PendingRocketInteriorDestructions")?.GetValue(ClusterManager.Instance);
                args = new object[] { ClusterManager.Instance.WorldContainers, pending, size, null };
                var need = (Vector2I)GridOffsetNew.Invoke(null, args);
                return need.X <= Grid.WidthInCells && need.Y <= Grid.HeightInCells;
            }
            if (GridOffsetOld != null)
            {
                args = new object[] { ClusterManager.Instance.WorldContainers, size, null };
                var need = (Vector2I)GridOffsetOld.Invoke(null, args);
                return need.X <= Grid.WidthInCells && need.Y <= Grid.HeightInCells;
            }
            return true;
        }

        /// <summary><c>BestFit.GetGridOffset</c> with the pending-removal list (game build 27244950 on), or null.</summary>
        private static readonly System.Reflection.MethodInfo GridOffsetNew =
            AccessTools.GetDeclaredMethods(typeof(BestFit)).Find(m => m.Name == "GetGridOffset" && m.GetParameters().Length == 4);

        /// <summary><c>BestFit.GetGridOffset</c> without it (earlier builds), or null.</summary>
        private static readonly System.Reflection.MethodInfo GridOffsetOld =
            AccessTools.GetDeclaredMethods(typeof(BestFit)).Find(m => m.Name == "GetGridOffset" && m.GetParameters().Length == 3);
    }

    /// <summary>Greys out "Change module" while the module's interior is still being made.</summary>
    [HarmonyPatch(typeof(ReorderableBuilding), nameof(ReorderableBuilding.CanChangeModule))]
    internal static class CanChangeModulePatch
    {
        /// <summary>Runs after the game's own test.</summary>
        /// <param name="__instance">The module.</param>
        /// <param name="__result">The game's answer, turned to false while the interior is pending.</param>
        private static void Postfix(ReorderableBuilding __instance, ref bool __result)
        {
            if (__result && InteriorGuard.InteriorPending(__instance)) __result = false;
        }
    }

    /// <summary>Refuses a module change that arrives anyway (a stale button press) while the interior is pending.</summary>
    [HarmonyPatch(typeof(ReorderableBuilding), nameof(ReorderableBuilding.ConvertModule))]
    internal static class ConvertModulePatch
    {
        /// <summary>Runs before the game changes the module.</summary>
        /// <param name="__instance">The module being changed.</param>
        /// <param name="__result">Null, the game's own "not changed" answer, when refused.</param>
        /// <returns>False to skip the change; true to let the game's method run unchanged.</returns>
        private static bool Prefix(ReorderableBuilding __instance, ref UnityEngine.GameObject __result)
        {
            if (!InteriorGuard.InteriorPending(__instance))
            {
                InstantiatePatch.Converting = true;
                return true;
            }
            Debug.Log($"{Mod.LogPrefix} {__instance.name}: not changed yet, its interior is still being made.");
            __result = null;
            return false;
        }

        /// <summary>Runs after the change, whether or not it threw: the new order has been made by then.</summary>
        private static void Finalizer() => InstantiatePatch.Converting = false;
    }
}
