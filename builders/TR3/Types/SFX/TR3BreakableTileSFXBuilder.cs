using TRLevelControl.Helpers;
using TRLevelControl.Model;
using TRXInjectionTool.Actions;
using TRXInjectionTool.Control;

namespace TRXInjectionTool.Types.TR3.SFX;

public class TR3BreakableTileSFXBuilder : InjectionBuilder
{
    public override List<InjectionData> Build()
    {
        var level = _control3.Read($"Resources/TR3/{TR3LevelNames.THAMES}");
        var data = InjectionData.Create(TRGameVersion.TR3, InjectionType.General, "breakable_tile_sfx");
        data.SFX.Add(TRSFXData.Create(TR3SFX.RockFallCrumble, level.SoundEffects[TR3SFX.RockFallCrumble]));
        data.SFX.Add(TRSFXData.Create(TR3SFX.RockFallLand, level.SoundEffects[TR3SFX.RockFallLand]));
        return [data];
    }
}
