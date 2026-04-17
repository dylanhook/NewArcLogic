using System;

namespace NewArcLogic.Scoring;

internal static class ScoreDefinitionContext
{
    [ThreadStatic] private static int _overrideDepth;

    public static bool OverrideActive => _overrideDepth > 0;

    public static void Enter() => _overrideDepth++;

    public static void Exit()
    {
        if (_overrideDepth > 0) _overrideDepth--;
    }
}