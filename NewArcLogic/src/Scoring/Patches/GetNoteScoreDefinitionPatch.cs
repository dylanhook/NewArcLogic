using HarmonyLib;

namespace NewArcLogic.Scoring.Patches;

[HarmonyPatch(typeof(ScoreModel), nameof(ScoreModel.GetNoteScoreDefinition))]
internal static class GetNoteScoreDefinitionPatch
{
    [HarmonyPrefix]
    private static bool Prefix(ref ScoreModel.NoteScoreDefinition? __result)
    {
        if (!ScoreDefinitionContext.OverrideActive) return true;
        __result = DualArcScoreDefinition.Instance;
        return false;
    }
}