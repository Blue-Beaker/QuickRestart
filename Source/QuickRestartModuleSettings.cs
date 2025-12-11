using Microsoft.Xna.Framework.Input;

namespace Celeste.Mod.QuickRestart;

public class QuickRestartModuleSettings : EverestModuleSettings {
    [DefaultButtonBinding(buttons: new Buttons[0], keys: new []{Keys.R})]
    public ButtonBinding Retry { get; set; }

    public bool DisableOnGolden { get; set; } = true;
    
}