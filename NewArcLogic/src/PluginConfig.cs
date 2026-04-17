using System.Runtime.CompilerServices;
using IPA.Config.Stores;

[assembly: InternalsVisibleTo(GeneratedStore.AssemblyVisibilityTarget)]

namespace NewArcLogic;

internal class PluginConfig
{
    public static PluginConfig Instance { get; set; } = null!;

    public virtual bool Enabled { get; set; } = true;

    public virtual void Changed() => Plugin.Instance?.ReconcilePatchState();
}