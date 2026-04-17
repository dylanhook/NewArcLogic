using HarmonyLib;

namespace NewArcLogic.Scoring.Patches;

[HarmonyPatch(typeof(CutScoreBuffer), nameof(CutScoreBuffer.Init))]
internal static class CutScoreBufferInitPatch
{
    [HarmonyPrefix]
    private static void Prefix(in NoteCutInfo noteCutInfo, out bool __state)
    {
        __state = ArcConnectionTracker.IsDualArc(noteCutInfo.noteData);
        if (__state) ScoreDefinitionContext.Enter();
    }

    [HarmonyFinalizer]
    private static void Finalizer(bool __state)
    {
        if (__state) ScoreDefinitionContext.Exit();
    }
}