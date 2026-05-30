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
        if(!QuickRestartModule.Settings.Retry.Pressed)
            return;

        Level level = (Level) player.Scene;

        // 检查是否在过场动画中、游戏冻结/暂停、或重试被禁用
        if(level.InCutscene || level.FrozenOrPaused || !level.CanRetry || level.PauseLock)
            return;

        // 如果启用了金草莓保护, 检查玩家是否携带金草莓
        if(QuickRestartModule.Settings.DisableOnGolden && level.Session.GrabbedGolden)
            return;

        player.Die(new Microsoft.Xna.Framework.Vector2(0,0), false, true);
    }
}