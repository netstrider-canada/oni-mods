using HarmonyLib;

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
            if (!InteriorGuard.InteriorPending(__instance)) return true;
            Debug.Log($"{Mod.LogPrefix} {__instance.name}: not changed yet, its interior is still being made.");
            __result = null;
            return false;
        }
    }
}
