using TRLevelControl.Helpers;
using TRLevelControl.Model;
using TRXInjectionTool.Actions;
using TRXInjectionTool.Control;

namespace TRXInjectionTool.Types.TR4.FD;

public class TR4TrainFDBuilder : FDBuilder
{
    public override List<InjectionData> Build()
    {
        var data = InjectionData.Create(TRGameVersion.TR4, InjectionType.FDFix, "train_fd");
        CreateDefaultTests(data, $"TR4/{TR4LevelNames.TRAIN}");
        data.FloorEdits.Add(CreateSecretTriggerFix());

        return [data];
    }

    private static TRFloorDataEdit CreateSecretTriggerFix()
    {
        // Align the secret trigger between rooms 43 and 45 (flip variants).
        return new()
        {
            RoomIndex = 43,
            X = 2,
            Z = 3,
            Fixes = [new FDTrigParamFix
            {
                ActionType = FDTrigAction.SecretFound,
                OldParam = 3,
                NewParam = 0,
            }],
        };
    }
}
