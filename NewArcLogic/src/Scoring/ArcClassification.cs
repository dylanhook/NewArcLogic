namespace NewArcLogic.Scoring;

internal sealed class ArcClassification
{
    public volatile bool HasArcHead;

    public volatile bool HasArcTail;

    public volatile bool HasChainHead;

    public bool IsDualArc => HasArcTail && (HasArcHead || HasChainHead);
}