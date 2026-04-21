using SwiftlyS2.Shared;
using SwiftlyS2.Shared.Plugins;
namespace FallenMovementUnlocker;

[PluginMetadata(Id = "FallenMovementUnlocker", Version = "1.0.1", Name = "FallenMovementUnlocker", Author = "Source2ZE, ported by Slime to SwiftlyS2")]
public sealed class FallenMovementUnlocker(ISwiftlyCore core) : BasePlugin(core)
{
    public override void Load(bool hotReload)
    {
        Core.GameData.ApplyPatch("MovementUnlocker");
    }

    public override void Unload()
    {
    }
}