using System;
using System.Collections.Generic;
using System.Globalization;
using HarmonyLib;
using UnityEngine;

namespace HonestInstantMop
{
    /// <summary>
    /// What the mod remembers between patches: which Mop markers it may act on, its own liquid watch
    /// per marker, and which requests the sim has not answered yet. Every collection holds live
    /// objects only; the clean-up patch removes a marker as it goes.
    /// </summary>
    internal static class MopState
    {
        /// <summary>Mop markers created by the Mop tool in the running game: only these are mopped at once.</summary>
        public static readonly HashSet<Moppable> Ours = new HashSet<Moppable>();

        /// <summary>The cell the Mop tool is placing a marker on right now (set only inside <c>MopTool.OnDragTool</c>), or -1.</summary>
        public static int PlacingCell = -1;

        /// <summary>The mod's own liquid-changed watch per marker, over the same three cells the game mops.</summary>
        public static readonly Dictionary<Moppable, HandleVector<int>.Handle> Watches = new Dictionary<Moppable, HandleVector<int>.Handle>();

        /// <summary>
        /// Requests sent to the sim and not answered yet, keyed by (marker, cell), with
        /// <c>Time.unscaledTime</c> at the moment of asking. A second request before the answer is
        /// skipped; one older than a second is treated as answered.
        /// </summary>
        public static readonly Dictionary<(Moppable marker, int cell), float> Asked = new Dictionary<(Moppable, int), float>();

        /// <summary>Markers whose "left to duplicants" line has been logged, so it is logged once per marker.</summary>
        public static readonly HashSet<Moppable> Told = new HashSet<Moppable>();

        /// <summary>The game's own answer handler (<c>Moppable.OnCellMopped</c>) bound to each marker, made once per marker.</summary>
        public static readonly Dictionary<Moppable, Action<Sim.MassConsumedCallback, object>> GameHandlers =
            new Dictionary<Moppable, Action<Sim.MassConsumedCallback, object>>();

        /// <summary>The marker's own cell and the cells either side, in the same order as <c>Moppable.offsets</c>.</summary>
        public static readonly CellOffset[] Offsets = { new CellOffset(0, 0), new CellOffset(1, 0), new CellOffset(-1, 0) };

        /// <summary>The game's private <c>Moppable.OnCellMopped</c>, which makes the bottle and feeds the "-mass" pop-up.</summary>
        public static readonly System.Reflection.MethodInfo OnCellMopped = AccessTools.Method(typeof(Moppable), "OnCellMopped");
    }

    /// <summary>The honesty rule shared with the other Honest mods (copied, never referenced).</summary>
    public static class MopRules
    {
        /// <summary>
        /// True when a living duplicant is on this asteroid or in a rocket landed on it: the same
        /// reach Honest Instant Dig's <c>DigRules.AnyDuplicantOn</c> uses.
        /// </summary>
        /// <param name="worldId">The asteroid's world id (<c>Grid.WorldIdx</c> of the cell).</param>
        /// <returns>False when nobody there could do the work.</returns>
        public static bool AnyDuplicantOn(int worldId) =>
            Components.LiveMinionIdentities.GetWorldItems(worldId, true).Count > 0;
    }

    /// <summary>
    /// Marks a Mop marker as ours when the Mop tool creates it. The game's own refusals (not a
    /// liquid, no floor, more than 150 kg, a marker already there) and its debug branch are untouched.
    /// </summary>
    [HarmonyPatch(typeof(MopTool), "OnDragTool")]
    internal static class MopToolPatch
    {
        /// <summary>Records whether the tool may create a new marker on this cell, and which cell it is.</summary>
        /// <param name="cell">The cell being given a Mop order.</param>
        /// <param name="__state">True when the cell had no marker and debug instant mode is off.</param>
        private static void Prefix(int cell, out bool __state)
        {
            __state = Grid.IsValidCell(cell) && !DebugHandler.InstantBuildMode && Grid.Objects[cell, 8] == null;
            if (__state) MopState.PlacingCell = cell;
        }

        /// <summary>Marks the marker the game just created.</summary>
        /// <param name="cell">The cell given the order.</param>
        /// <param name="__state">The prefix's record.</param>
        private static void Postfix(int cell, bool __state)
        {
            MopState.PlacingCell = -1;
            if (!__state) return;
            GameObject go = Grid.Objects[cell, 8];
            if (go == null) return;
            Moppable m = go.GetComponent<Moppable>();
            if (m != null) MopState.Ours.Add(m);
        }

        /// <summary>Clears the placing cell even when the game's method throws.</summary>
        /// <param name="__exception">The exception the game's method threw, or null.</param>
        /// <returns>The same exception, so the game sees it unchanged.</returns>
        private static Exception Finalizer(Exception __exception)
        {
            MopState.PlacingCell = -1;
            return __exception;
        }
    }

    /// <summary>
    /// The acting hook: after the marker's own <c>OnSpawn</c>, start the mod's watch over its three
    /// cells and mop them at once.
    /// </summary>
    [HarmonyPatch(typeof(Moppable), "OnSpawn")]
    internal static class MoppableSpawnPatch
    {
        /// <summary>Starts watching and mopping a marker of ours.</summary>
        /// <param name="__instance">The Mop marker.</param>
        private static void Postfix(Moppable __instance)
        {
            if (__instance == null || __instance.gameObject == null) return;
            int cell = Grid.PosToCell(__instance);
            if (!MopState.Ours.Contains(__instance))
            {
                if (MopState.PlacingCell != cell) return;
                MopState.Ours.Add(__instance);
            }
            // The game's OnSpawn deletes a marker with no liquid to mop, or the cell's marker is another one.
            if (!Grid.IsValidCell(cell) || Grid.Objects[cell, 8] != __instance.gameObject) return;
            if (!MopState.Watches.ContainsKey(__instance))
            {
                Moppable m = __instance;
                // The game's own watch covers only the marker's cell; this one covers all three.
                MopState.Watches[m] = GameScenePartitioner.Instance.Add("HonestInstantMop", m.gameObject,
                    new Extents(cell, MopState.Offsets), GameScenePartitioner.Instance.liquidChangedLayer, _ => MopNow.Try(m));
            }
            MopNow.Try(__instance);
        }
    }

    /// <summary>Forgets a marker as it is removed.</summary>
    [HarmonyPatch(typeof(Moppable), "OnCleanUp")]
    internal static class MoppableCleanUpPatch
    {
        /// <summary>Frees the marker's watch and drops it from every collection. Answers still in flight are handled by <see cref="MopNow"/>.</summary>
        /// <param name="__instance">The marker being removed.</param>
        private static void Prefix(Moppable __instance)
        {
            if (MopState.Watches.TryGetValue(__instance, out HandleVector<int>.Handle handle))
            {
                GameScenePartitioner.Instance.Free(ref handle);
                MopState.Watches.Remove(__instance);
            }
            MopState.Ours.Remove(__instance);
            MopState.Told.Remove(__instance);
            MopState.GameHandlers.Remove(__instance);
            var keys = new List<(Moppable, int)>();
            foreach (var k in MopState.Asked.Keys) if (ReferenceEquals(k.marker, __instance)) keys.Add(k);
            foreach (var k in keys) MopState.Asked.Remove(k);
        }
    }

    /// <summary>
    /// Mops a marker of ours now: the same per-cell request the game's own mopping makes
    /// (<c>Moppable.MopCell</c>), answered by the game's own handler, for each of the three cells that
    /// holds a liquid of at most the Mop tool's 150 kg limit.
    /// </summary>
    internal static class MopNow
    {
        /// <summary>Asks the sim for the liquid in the marker's cells, when an honest duplicant could mop it.</summary>
        /// <param name="m">The Mop marker.</param>
        public static void Try(Moppable m)
        {
            int cell = -1;
            try
            {
                if (m == null || m.gameObject == null || !MopState.Ours.Contains(m)) return;
                cell = Grid.PosToCell(m);
                if (!Grid.IsValidCell(cell) || Grid.Objects[cell, 8] != m.gameObject) return;
                if (DebugHandler.InstantBuildMode) return;
                if (!MopRules.AnyDuplicantOn(Grid.WorldIdx[cell]))
                {
                    if (MopState.Told.Add(m)) Debug.Log($"{Mod.LogPrefix} left to duplicants: mop at cell {cell}, no living duplicant on this asteroid.");
                    return;
                }
                foreach (CellOffset offset in MopState.Offsets)
                {
                    int c = Grid.OffsetCell(cell, offset);
                    if (!Grid.IsValidCell(c) || !Grid.Element[c].IsLiquid) continue;
                    float mass = Grid.Mass[c];
                    // A tile above the Mop tool's limit is never touched, side tiles included.
                    if (mass <= 0f || mass > MopTool.maxMopAmt) continue;
                    if (MopState.Asked.TryGetValue((m, c), out float at) && Time.unscaledTime - at < 1f) continue;
                    MopState.Asked[(m, c)] = Time.unscaledTime;
                    Moppable.MopCell(c, mass, Answer(m, c, cell));
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"{Mod.LogPrefix} failed at cell {cell}, leaving the mop to duplicants: {ex}");
            }
        }

        /// <summary>The handler for one request: the game's own bottle when the marker lives, the same bottle made here when it is gone.</summary>
        /// <param name="m">The marker that asked.</param>
        /// <param name="c">The cell the liquid was taken from.</param>
        /// <param name="cell">The marker's own cell, where the bottle goes.</param>
        /// <returns>The callback for <c>Moppable.MopCell</c>.</returns>
        private static Action<Sim.MassConsumedCallback, object> Answer(Moppable m, int c, int cell) => (info, data) =>
        {
            try
            {
                MopState.Asked.Remove((m, c));
                if (info.mass <= 0f) return;
                Element element = ElementLoader.elements[info.elemIdx];
                if (m != null)
                {
                    if (!MopState.GameHandlers.TryGetValue(m, out var game))
                    {
                        game = (Action<Sim.MassConsumedCallback, object>)Delegate.CreateDelegate(
                            typeof(Action<Sim.MassConsumedCallback, object>), m, MopState.OnCellMopped);
                        MopState.GameHandlers[m] = game;
                    }
                    game(info, data);
                }
                else
                {
                    // The order was cancelled or removed before the sim answered: the liquid has already
                    // left the tile, so make the bottle the game's handler would have made. Nothing is lost.
                    LiquidSourceManager.Instance.CreateChunk(element, info.mass, info.temperature, info.diseaseIdx, info.diseaseCount,
                        Grid.CellToPosCCC(cell, Grid.SceneLayer.Ore));
                }
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "{0} mopped {1} at cell {2}: {3:0.##} kg", Mod.LogPrefix, element.id, c, info.mass));
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"{Mod.LogPrefix} failed at cell {c} while bottling: {ex}");
            }
        };
    }
}
