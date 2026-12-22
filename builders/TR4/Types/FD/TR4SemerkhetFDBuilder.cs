using TRLevelControl.Helpers;
using TRLevelControl.Model;
using TRXInjectionTool.Actions;
using TRXInjectionTool.Control;

namespace TRXInjectionTool.Types.TR4.FD;

public class TR4SemerkhetFDBuilder : FDBuilder
{
    public override List<InjectionData> Build()
    {
        var data = InjectionData.Create(TRGameVersion.TR4, InjectionType.FDFix, "semerkhet_fd");
        CreateDefaultTests(data, $"TR4/{TR4LevelNames.SEMERKHET}");
        data.FloorEdits.AddRange(FixFlameEmitterTriggers());

        return [data];
    }

    private static IEnumerable<TRFloorDataEdit> FixFlameEmitterTriggers()
    {
        var level = _control4.Read($"Resources/TR4/{TR4LevelNames.SEMERKHET}");
        foreach (ushort z in new ushort[] { 2, 3 })
        {
            var trigger = GetTrigger(level, 78, 5, z).Clone() as FDTriggerEntry;
            trigger.OneShot = false;
            yield return MakeTrigger(level, 78, 5, z, trigger);
        }
    }
}
