using System;

namespace Celeste.Mod.QuickRestart;

public class QuickRestartModule : EverestModule {
    public static QuickRestartModule Instance { get; private set; }

    public override Type SettingsType => typeof(QuickRestartModuleSettings);
    public static QuickRestartModuleSettings Settings => (QuickRestartModuleSettings) Instance._Settings;

    public override Type SessionType => typeof(QuickRestartModuleSession);
    public static QuickRestartModuleSession Session => (QuickRestartModuleSession) Instance._Session;

    public override Type SaveDataType => typeof(QuickRestartModuleSaveData);
    public static QuickRestartModuleSaveData SaveData => (QuickRestartModuleSaveData) Instance._SaveData;

    public QuickRestartModule() {
        Instance = this;
#if DEBUG
        // debug builds use verbose logging
        Logger.SetLogLevel(nameof(QuickRestartModule), LogLevel.Verbose);
#else
        // release builds use info logging to reduce spam in log files
        Logger.SetLogLevel(nameof(QuickRestartModule), LogLevel.Info);
#endif
    }

    public override void Load() {
        Everest.Events.Player.OnBeforeUpdate += OnBeforePlayerUpdate;
    }

    public override void Unload() {
        Everest.Events.Player.OnBeforeUpdate -= OnBeforePlayerUpdate;
    }

    public void OnBeforePlayerUpdate(Player player) {
        if(QuickRestartModule.Settings.Retry.Pressed && 
            !(QuickRestartModule.Settings.DisableOnGolden && false /* TODO: check if player has golden strawberry */)) {
            player.Die(new Microsoft.Xna.Framework.Vector2(0,0), false, true);
        }
    }
}