namespace NewArcLogic.Scoring;

internal static class DualArcScoreDefinition
{
    internal static readonly ScoreModel.NoteScoreDefinition Instance =
    new(maxCenterDistanceCutScore: 15,
    minBeforeCutScore: 70,
    maxBeforeCutScore: 70,
    minAfterCutScore: 30,
    maxAfterCutScore: 30,
    fixedCutScore: 0);
}