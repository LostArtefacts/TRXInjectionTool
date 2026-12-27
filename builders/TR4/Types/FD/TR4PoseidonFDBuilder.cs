using TRLevelControl.Helpers;
using TRLevelControl.Model;
using TRXInjectionTool.Actions;
using TRXInjectionTool.Control;

namespace TRXInjectionTool.Types.TR4.FD;

public class TR4PoseidonFDBuilder : FDBuilder
{
    private const short _lyingSkeleton = 31;
    private const short _missingSkeleton = 32;

    public override List<InjectionData> Build()
    {
        var data = InjectionData.Create(TRGameVersion.TR4, InjectionType.FDFix, "poseidon_fd");
        CreateDefaultTests(data, $"TR4/{TR4LevelNames.POSEIDON}");
        data.FloorEdits.AddRange(FixSkeletonTriggers());

        return [data];
    }

    // The two triggers that wake the lying skeleton in room 44 leave out the
    // second skeleton beside it.
    private static IEnumerable<TRFloorDataEdit> FixSkeletonTriggers()
    {
        var level = _control4.Read($"Resources/TR4/{TR4LevelNames.POSEIDON}");
        foreach (ushort x in new ushort[] { 1, 2 })
        {
            var trigger = GetTrigger(level, 44, x, 3).Clone() as FDTriggerEntry;
            int index = trigger.Actions.FindIndex(a => a.Action == FDTrigAction.Object && a.Parameter == _lyingSkeleton);
            trigger.Actions.Insert(index + 1, new FDActionItem
            {
                Action = FDTrigAction.Object,
                Parameter = _missingSkeleton,
            });
            yield return MakeTrigger(level, 44, x, 3, trigger);
        }
    }
}
