using TRLevelControl.Helpers;
using TRLevelControl.Model;
using TRXInjectionTool.Actions;
using TRXInjectionTool.Control;

namespace TRXInjectionTool.Types.TR4.FD;

public class TR4CoastalFDBuilder : FDBuilder
{
    public override List<InjectionData> Build()
    {
        var data = InjectionData.Create(TRGameVersion.TR4, InjectionType.FDFix, "coastal_fd");
        CreateDefaultTests(data, $"TR4/{TR4LevelNames.COASTAL}");
        data.FloorEdits.AddRange(FixSkeletonTriggers());

        return [data];
    }

    // The three triggers that raise the skeletons of room 170 use a partial
    // mask, so the skeletons never get all of their activation bits.
    private static IEnumerable<TRFloorDataEdit> FixSkeletonTriggers()
    {
        var level = _control4.Read($"Resources/TR4/{TR4LevelNames.COASTAL}");
        foreach (ushort z in new ushort[] { 1, 2, 3 })
        {
            var trigger = GetTrigger(level, 170, 3, z).Clone() as FDTriggerEntry;
            trigger.Mask = 31;
            yield return MakeTrigger(level, 170, 3, z, trigger);
        }
    }
}
