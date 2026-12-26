using TRImageControl.Packing;
using TRLevelControl.Helpers;
using TRLevelControl.Model;
using TRXInjectionTool.Control;

namespace TRXInjectionTool.Types.TR4.Objects;

public class TR4GrenadeColourBuilder : InjectionBuilder
{
    // The band around the grenade is the only part that has a colour. Each
    // ammo item has a band of its own on the same page, in a different place.
    private static readonly TR4Type[] _colours =
    [
        TR4Type.GrenadeGunAmmo1Item, TR4Type.GrenadeGunAmmo2Item, TR4Type.GrenadeGunAmmo3Item,
    ];

    public override List<InjectionData> Build()
    {
        var level = CreateLevel();
        var data = InjectionData.Create(level, InjectionType.General, "grenade_colours");
        return [data];
    }

    private static TR4Level CreateLevel()
    {
        var karnak = _control4.Read($"Resources/TR4/{TR4LevelNames.KARNAK}");
        AddColours(karnak, karnak.Models[TR4Type.Grenade]);

        var level = _control4.Read($"Resources/TR4/{TR4LevelNames.KARNAK}");
        ResetLevel(level, 1);
        level.Images.Objects.Images16.Add(new() { Pixels = new ushort[256 * 256] });

        var model = karnak.Models[TR4Type.Grenade];
        var regions = new TR4TexturePacker(karnak, TRGroupPackingMode.Object)
            .GetMeshRegions(model.Meshes).Values.SelectMany(v => v).ToList();
        var packer = new TR4TexturePacker(level, TRGroupPackingMode.Object);
        packer.AddRectangles(regions);
        packer.Pack(true);

        level.ObjectTextures.AddRange(regions.SelectMany(r => r.Segments.Select(s => s.Texture as TRObjectTexture)));
        model.Meshes
            .SelectMany(m => m.TexturedFaces)
            .Distinct()
            .ToList()
            .ForEach(f => f.Texture = (ushort)level.ObjectTextures.IndexOf(karnak.ObjectTextures[f.Texture]));

        level.Models[TR4Type.Grenade] = model;
        return level;
    }

    private static void AddColours(TR4Level level, TRModel model)
    {
        // Adds a yellow and a blue mesh after the red one. The extra meshes
        // have no effect on the pose, so the animation gets a zero rotation
        // for each and the bones place them at the origin.
        var red = model.Meshes[0];
        var redBand = GetBand(level, red.TexturedRectangles);
        var redBandTexture = level.ObjectTextures[redBand.Texture];
        var origin = GetBand(level, level.Models[_colours[0]].Meshes[0].TexturedRectangles);
        var originPosition = level.ObjectTextures[origin.Texture].Position;

        foreach (var type in _colours.Skip(1))
        {
            var band = GetBand(level, level.Models[type].Meshes[0].TexturedRectangles);
            var position = level.ObjectTextures[band.Texture].Position;

            var texture = (TRObjectTexture)redBandTexture.Clone();
            texture.Position = new(
                redBandTexture.Position.X + position.X - originPosition.X,
                redBandTexture.Position.Y + position.Y - originPosition.Y);
            level.ObjectTextures.Add(texture);

            var mesh = red.Clone();
            foreach (var face in mesh.TexturedFaces.Where(f => f.Texture == redBand.Texture))
            {
                face.Texture = (ushort)(level.ObjectTextures.Count - 1);
            }
            model.Meshes.Add(mesh);
            model.MeshTrees.Add(new());
        }

        foreach (var frame in model.Animations.SelectMany(a => a.Frames))
        {
            frame.Rotations.AddRange(_colours.Skip(1).Select(_ => new TRAnimFrameRotation()));
        }
    }

    private static TRMeshFace GetBand(TR4Level level, List<TRMeshFace> faces)
    {
        return faces.First(f => level.ObjectTextures[f.Texture].Size == new System.Drawing.Size(24, 12));
    }
}
