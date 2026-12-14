using TRLevelControl.Helpers;
using TRLevelControl.Model;
using TRXInjectionTool.Actions;
using TRXInjectionTool.Control;
using TRXInjectionTool.Util;

namespace TRXInjectionTool.Types.TR4.Misc;

public class TR4TrainDeathBuilder : InjectionBuilder
{
    private const int _trainDeathAnim = 372;

    // The animation moves Lara by about 20 sectors, which does not take her out
    // of the fog. A larger scale puts the camera pan too fast at the start.
    private const double _scale = 1.3;

    public override string ID => "train_death";

    public override List<InjectionData> Build()
    {
        var level = _control4.Read($"Resources/TR4/{TR4LevelNames.TRAIN}");
        level.SoundEffects.Clear();

        var model = level.Models[TR4Type.Lara];
        var frames = model.Animations[_trainDeathAnim].Frames;
        foreach (var frame in frames)
        {
            frame.OffsetZ = (short)Math.Round(frame.OffsetZ * _scale);
            frame.Bounds = TRAnimBoundsCalculator.ComputeFrameBounds(model, frame);
        }

        // The death camera aims at the centre of the bounds, which swings with
        // each roll of the body. Move each box so that its centre stays at a
        // fixed height and a fixed distance from the root offset.
        double avgY = frames.Average(f => (f.Bounds.MinY + f.Bounds.MaxY) / 2.0);
        double avgZ = frames.Average(f => (f.Bounds.MinZ + f.Bounds.MaxZ) / 2.0 - f.OffsetZ);
        foreach (var frame in frames)
        {
            var bounds = frame.Bounds;
            short dy = (short)Math.Round(avgY - (bounds.MinY + bounds.MaxY) / 2.0);
            short dz = (short)Math.Round(frame.OffsetZ + avgZ - (bounds.MinZ + bounds.MaxZ) / 2.0);
            bounds.MinY += dy;
            bounds.MaxY += dy;
            bounds.MinZ += dz;
            bounds.MaxZ += dz;
        }

        var data = InjectionData.Create(TRGameVersion.TR4, InjectionType.General, "train_death");
        CreateDefaultTests(data, $"TR4/{TR4LevelNames.TRAIN}");
        data.FrameReplacements.AddRange(TRFrameReplacement.CreateFrom(level, TR4Type.Lara, [_trainDeathAnim]));
        return [data];
    }
}
