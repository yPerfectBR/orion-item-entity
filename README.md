# Orion Item Entity

Marker/documentation plugin for `minecraft:item`. Registers **no traits**.

- **Manifest id:** `orion:item-entity`
- **Provides:** `orion:item-entity`
- **Soft depend (load before):** `orion:entity-movement`, `orion:entity-gravity`, `orion:entity-collision`
- **SDK:** Orion.Api / PluginContracts **0.1.6+** (Api-only; no `Orion.dll`)

## Why this plugin does nothing

`Orion.Entity.ItemEntity` (`src/Orion/Entity/ItemEntity.cs` in OrionServerBE) stays in core. It is
tightly coupled to internal, non-Api types with no Api-only equivalent exposed yet:

- Inherits `Orion.Entity.Entity` directly and overrides `Spawn`/`SpawnTo`/`OnPhysicsTick`.
- Holds an `Orion.Item.ItemStack` (not `IItemStack`) and calls `ToNetworkStack()` /
  `CanStackWith()` / raw NBT (`ExtraData.Nbt`) comparisons for stack merging.
- Builds and broadcasts raw protocol packets directly (`AddItemActorPacket`, `TakeItemActorPacket`,
  `RemoveActorPacket`, `ItemInstance`, `LegacyItem`).
- Iterates `Orion.Server.Sessions` and calls `Player.CollectItem(ItemStack)` for pickup — both
  internal, core-only APIs.
- Calls `Dimension.GetGameplayPermutation`, `Dimension.GetEntities()`, `Dimension.RemoveEntity`, and
  `Orion.World.Tickable` — none of which are on `IDimension`/`IEntity` today.

None of the above has an `EntityTraitBase`-shaped equivalent to extract into a trait — the merge and
pickup logic lives directly on the `ItemEntity` class, not in a separate trait, so there is nothing
for `RegisterFromAssembly` to pick up. Migrating it fully would require significantly expanding the
`Orion.Api` surface (item pickup API, packet broadcast API, session enumeration, raw NBT-aware
stack equality) which is out of scope for this phase.

`minecraft:item`'s `EntityType` stub registration also stays in `EntityRegistry` in core for the
same reason.

## What already moved out

Dropped-item **physics** (gravity, collision, movement) already come exclusively from the
`orion:entity-gravity`, `orion:entity-collision`, and `orion:entity-movement` plugins — `ItemEntity`
itself contains no gravity/collision/movement code, only spawn/merge/pickup. This plugin's
`softdepend` on those three (`load: before`) documents that a fully-featured dropped-item experience
needs them loaded, without hard-coupling `orion:item-entity` to any one of them.

## Purpose

This plugin exists purely so `orion:item-entity` is a resolvable `provides`/`depend` id — other
plugins or docs that want to declare "item entities are supported on this server" can `softdepend`
on it without depending on a specific physics plugin.

## CI

GitHub Actions builds the plugin, runs `PackageReferenceTests`, checks out [OrionServerBE](https://github.com/OrionBedrock/OrionServerBE), and smoke-boots the server with this plugin loaded.
