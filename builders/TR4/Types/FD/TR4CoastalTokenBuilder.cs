using TRLevelControl.Helpers;
using TRLevelControl.Model;
using TRXInjectionTool.Actions;
using TRXInjectionTool.Control;

namespace TRXInjectionTool.Types.TR4.FD;

public class TR4CoastalTokenBuilder : FDBuilder
{
    private const short _room = 148;
    private const short _tokenFlipEffect = 200;
    private const short _tokenLandedFrame = 31;
    private const short _pickupItem = 57;

    public override List<InjectionData> Build()
    {
        var level = _control4.Read($"Resources/TR4/{TR4LevelNames.COASTAL}");
        var floorEdits = FixTokenTriggers(level).ToList();

        // The falling token ends with a flip effect, which lets TRX show the
        // pickup when the token has landed.
        var token = level.Models[TR4Type.Animating6];
        ResetLevel(level);
        level.Models[TR4Type.Animating6] = token;
        token.Animations[0].Commands.Add(new TRFXCommand
        {
            FrameNumber = _tokenLandedFrame,
            EffectID = _tokenFlipEffect,
        });

        var data = InjectionData.Create(level, InjectionType.General, "coastal_token");
        CreateDefaultTests(data, $"TR4/{TR4LevelNames.COASTAL}");
        data.Animations.Clear();
        data.AnimFrames.Clear();
        data.AnimChanges.Clear();
        data.AnimDispatches.Clear();
        data.Models.Clear();
        data.FloorEdits.AddRange(floorEdits);
        data.AnimCmdEdits.Add(new()
        {
            TypeID = (int)TR4Type.Animating6,
            RawCount = data.AnimCommands.Count,
            TotalCount = token.Animations[0].Commands.Count,
        });

        return [data];
    }

    // The three triggers in front of the token wall start the token and the
    // pickup together. Only the token is left to them.
    private static IEnumerable<TRFloorDataEdit> FixTokenTriggers(TR4Level level)
    {
        foreach (ushort z in new ushort[] { 1, 2, 3 })
        {
            var trigger = GetTrigger(level, _room, 2, z).Clone() as FDTriggerEntry;
            trigger.Actions.RemoveAll(a => a.Action == FDTrigAction.Object && a.Parameter == _pickupItem);
            yield return MakeTrigger(level, _room, 2, z, trigger);
        }
    }
}
