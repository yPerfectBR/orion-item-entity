using Orion.PluginContracts;

namespace OrionItemEntity;

/// <summary>
/// Marker/documentation plugin for <c>minecraft:item</c>. Registers no traits — <c>ItemEntity</c>
/// (spawn, nearby-merge, nearby-pickup) stays in OrionServerBE core because it is tightly coupled
/// to internal <c>Entity</c>, <c>ItemStack</c>, <c>Dimension</c>, <c>Player.CollectItem</c>, and raw
/// protocol packet types with no Api-only equivalent surface yet (see README for the full gap list).
/// Dropped-item physics (gravity, collision, movement) already come exclusively from
/// <c>orion:entity-gravity</c> / <c>orion:entity-collision</c> / <c>orion:entity-movement</c> — this
/// plugin exists so <c>orion:item-entity</c> is a resolvable dependency id for other plugins/docs
/// that want to depend on "item entities are supported" without depending on any one physics plugin.
/// </summary>
public sealed class OrionItemEntityPlugin : IOrionPlugin
{
    public string Id => "orion:item-entity";

    public Version Version { get; } = new(1, 0, 0);

    public void Load(IPluginLoadContext context)
    {
        // No-op by design: no ItemEntity-specific EntityTraitBase exists to extract. The
        // minecraft:item EntityType stub registration and ItemEntity class remain in core.
        _ = context;
    }

    public void OnEnable(IPluginContext context) => _ = context;

    public void OnWorldInitialize(IWorldInitContext context) => _ = context;

    public void OnDisable(IPluginContext context) => _ = context;
}
