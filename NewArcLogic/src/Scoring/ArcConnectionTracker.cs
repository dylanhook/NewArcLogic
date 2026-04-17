using System.Runtime.CompilerServices;

namespace NewArcLogic.Scoring;

internal static class ArcConnectionTracker
{
    private static readonly ConditionalWeakTable<NoteData, ArcClassification> _classifications = new();

    public static ArcClassification GetOrCreate(NoteData noteData)
    => _classifications.GetValue(noteData, static _ => new ArcClassification());

    public static bool IsDualArc(NoteData? noteData)
    {
        if (noteData is null) return false;
        return _classifications.TryGetValue(noteData, out var classification)
        && classification.IsDualArc;
    }
}