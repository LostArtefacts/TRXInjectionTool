using TRLevelControl.Helpers;
using TRLevelControl.Model;
using TRXInjectionTool.Actions;
using TRXInjectionTool.Control;

namespace TRXInjectionTool.Types.TR4.Objects;

public class TR4PharosPillarBuilder : InjectionBuilder
{
    private record Slot(TR4Type Source, TR4Type Target);

    // Cleopatra's Palaces puts the Pharos Pillar in the slots of the Pharos
    // Knot. The other Alexandria levels have the Pillar in the slots that
    // follow them.
    private static readonly Slot[] _slots =
    [
        new(TR4Type.PuzzleItem10, TR4Type.PuzzleItem11),
        new(TR4Type.PuzzleHole10, TR4Type.PuzzleHole11),
        new(TR4Type.PuzzleDone10, TR4Type.PuzzleDone11),
    ];

    public override List<InjectionData> Build()
    {
        var data = InjectionData.Create(TRGameVersion.TR4, InjectionType.General, "pharos_pillar");
        CreateDefaultTests(data, $"TR4/{TR4LevelNames.CLEOPATRA}");
        var level = _control4.Read($"Resources/TR4/{TR4LevelNames.CLEOPATRA}");

        foreach (var slot in _slots)
        {
            data.ObjectLinkEdits.Add(new()
            {
                BaseType = (int)slot.Target,
                SourceType = (int)slot.Source,
            });

            for (int i = 0; i < level.Entities.Count; i++)
            {
                if (level.Entities[i].TypeID != slot.Source)
                {
                    continue;
                }

                data.ItemFlagEdits.Add(new()
                {
                    Index = (short)i,
                    Item = new()
                    {
                        TypeID = (TR1Type)(int)slot.Target,
                        Flags = level.Entities[i].Flags,
                    },
                });
            }
        }

        return [data];
    }
}
