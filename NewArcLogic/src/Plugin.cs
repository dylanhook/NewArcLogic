using BeatSaberMarkupLanguage.Settings;
using HarmonyLib;
using IPA;
using IPA.Config;
using IPA.Config.Stores;
using System;
using System.Reflection;
using IPALogger = IPA.Logging.Logger;

namespace NewArcLogic;

[Plugin(RuntimeOptions.DynamicInit)]
public sealed class Plugin
{
    private const string HarmonyId = "com.dylan.newarclogic";
    private const string SettingsMenuName = "NewArcLogic";
    private const string SettingsResource = "NewArcLogic.Views.settings.bsml";

    internal static Plugin Instance { get; private set; } = null!;
    internal static IPALogger Log { get; private set; } = null!;

    private Harmony? _harmony;
    private bool _patched;

    [Init]
    public void Init(IPALogger logger, Config conf)
    {
        Instance = this;
        Log = logger;
        PluginConfig.Instance = conf.Generated<PluginConfig>();
        _harmony = new Harmony(HarmonyId);
    }

    [OnEnable]
    public void OnEnable()
    {
        try
        {
            ReconcilePatchState();
            BSMLSettings.instance.AddSettingsMenu(SettingsMenuName, SettingsResource, PluginConfig.Instance);
            Log.Info("loaded");
        }
        catch (Exception ex)
        {
            Log.Error($"failed to initialize: {ex}");
        }
    }

    [OnDisable]
    public void OnDisable()
    {
        try
        {
            BSMLSettings.instance.RemoveSettingsMenu(PluginConfig.Instance);
            RemovePatches();
        }
        catch (Exception ex)
        {
            Log.Error($"failed to tear down: {ex}");
        }
    }

    internal void ReconcilePatchState()
    {
        try
        {
            if (PluginConfig.Instance.Enabled) ApplyPatches();
            else RemovePatches();
        }
        catch (Exception ex)
        {
            Log.Error($"patch reconciliation failed: {ex}");
        }
    }

    private void ApplyPatches()
    {
        if (_patched) return;
        _harmony?.PatchAll(Assembly.GetExecutingAssembly());
        _patched = true;
        Log.Info("patches applied (ArcHeadArcTail / ChainHeadArcTail)");
    }

    private void RemovePatches()
    {
        if (!_patched) return;
        _harmony?.UnpatchSelf();
        _patched = false;
        Log.Info("patches removed");
    }
}