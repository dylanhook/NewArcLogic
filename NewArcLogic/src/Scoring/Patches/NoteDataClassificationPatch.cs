using HarmonyLib;

namespace NewArcLogic.Scoring.Patches;

internal static class NoteDataClassificationPatch
{
    [HarmonyPatch(typeof(NoteData), nameof(NoteData.ChangeToSliderHead))]
    internal static class ChangeToSliderHeadPatch
    {
        [HarmonyPostfix]
        private static void Postfix(NoteData __instance)
        => ArcConnectionTracker.GetOrCreate(__instance).HasArcHead = true;
    }

    [HarmonyPatch(typeof(NoteData), nameof(NoteData.ChangeToSliderTail))]
    internal static class ChangeToSliderTailPatch
    {
        [HarmonyPostfix]
        private static void Postfix(NoteData __instance)
        => ArcConnectionTracker.GetOrCreate(__instance).HasArcTail = true;
    }

    [HarmonyPatch(typeof(NoteData), nameof(NoteData.ChangeToBurstSliderHead))]
    internal static class ChangeToBurstSliderHeadPatch
    {
        [HarmonyPostfix]
        private static void Postfix(NoteData __instance)
        => ArcConnectionTracker.GetOrCreate(__instance).HasChainHead = true;
    }

    [HarmonyPatch(typeof(NoteData), nameof(NoteData.ChangeToGameNote))]
    internal static class ChangeToGameNotePatch
    {
        [HarmonyPostfix]
        private static void Postfix(NoteData __instance)
        {
            var classification = ArcConnectionTracker.GetOrCreate(__instance);
            classification.HasArcHead = false;
            classification.HasArcTail = false;
            classification.HasChainHead = false;
        }
    }
}