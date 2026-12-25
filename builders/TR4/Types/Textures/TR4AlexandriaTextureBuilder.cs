using TRLevelControl.Helpers;
using TRLevelControl.Model;
using TRXInjectionTool.Actions;
using TRXInjectionTool.Control;

namespace TRXInjectionTool.Types.TR4.Textures;

public class TR4AlexandriaTextureBuilder : TextureBuilder
{
    public override List<InjectionData> Build()
    {
        var data = InjectionData.Create(TRGameVersion.TR4, InjectionType.TextureFix, "alexandria_textures");
        CreateDefaultTests(data, $"TR4/{TR4LevelNames.ALEXANDRIA}");
        var level = _control4.Read($"Resources/TR4/{TR4LevelNames.ALEXANDRIA}");
        data.RoomEdits.AddRange(FixTrainWheels(level));
        data.RoomEdits.AddRange(FixTrainConnectors(level));

        return [data];
    }

    // Raises the train wheels to the height of the carriage, as in Desert
    // Railroad.
    private static IEnumerable<TRRoomStatic3DEdit> FixTrainWheels(TR4Level level)
    {
        const short room = 27;
        var carriage = level.Rooms[room].StaticMeshes[2];
        foreach (var index in new[] { 0, 1 })
        {
            var wheels = level.Rooms[room].StaticMeshes[index];
            yield return new()
            {
                RoomIndex = room,
                MeshIndex = (short)index,
                StaticMesh = new()
                {
                    X = wheels.X,
                    Y = carriage.Y,
                    Z = wheels.Z,
                    Angle = wheels.Angle,
                    Intensity = wheels.Colour,
                },
            };
        }
    }

    // Lowers the connector pieces at the carriage joint to the height they
    // have in Desert Railroad, and adds the two outer pieces on each side of
    // the joint that are missing in Alexandria. Each outer piece meets an end
    // of the cross with its open side, as in Desert Railroad.
    private static IEnumerable<TRRoomTextureEdit> FixTrainConnectors(TR4Level level)
    {
        const short room = 25;
        const int loopDrop = 512;
        const int loopSpacing = 1024;
        var carriage = level.Rooms[27].StaticMeshes[2];
        var loops = level.Rooms[room].StaticMeshes
            .Select((mesh, index) => (mesh, index))
            .Where(m => m.mesh.ID == TR4Type.Debris1)
            .ToList();
        var y = carriage.Y + loopDrop;

        foreach (var (mesh, index) in loops)
        {
            yield return new TRRoomStatic3DEdit
            {
                RoomIndex = room,
                MeshIndex = (short)index,
                StaticMesh = new()
                {
                    X = mesh.X,
                    Y = y,
                    Z = mesh.Z,
                    Angle = mesh.Angle,
                    Intensity = mesh.Colour,
                },
            };
        }

        var front = loops.Single(m => m.mesh.Angle == 0).mesh;
        var back = loops.Single(m => m.mesh.Angle != 0).mesh;
        var created = new[]
        {
            (room, back, back.Z - loopSpacing),
            (room, front, front.Z + loopSpacing),
        };
        foreach (var (roomIndex, source, z) in created)
        {
            yield return new TRRoomStatic3DCreate
            {
                RoomIndex = roomIndex,
                // Room statics are numbered from the first scenery slot.
                ID = (int)TR4Type.Debris1 - (int)TR4Type.SceneryBase,
                StaticMesh = new()
                {
                    X = source.X,
                    Y = y,
                    Z = z,
                    Angle = source.Angle,
                    Intensity = source.Colour,
                },
            };
        }
    }
}
