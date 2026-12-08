using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Numerics;
using Content.Shared._VDS.Barrier.Pulveris.Components;
using Content.Shared._VDS.Physics;
using Content.Shared.Physics;
using Robust.Shared.GameStates;
using Robust.Shared.Map;
using Robust.Shared.Physics.Systems;
using Robust.Shared.Utility;

namespace Content.Shared._VDS.Barrier.Pulveris.Systems;

public abstract class SharedPulverisBarrierControllerSystem : EntitySystem
{
    [Dependency] private readonly SharedUserInterfaceSystem _ui = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<PulverisBarrierControllerComponent, ComponentGetState>(OnControllerGetState);
        SubscribeLocalEvent<PulverisBarrierControllerComponent, ComponentHandleState>(OnControllerHandleState);

        SubscribeLocalEvent<PulverisBarrierControllerComponent, BoundUIOpenedEvent>(OnUIOpened);
    }

    private void OnControllerGetState(Entity<PulverisBarrierControllerComponent> ent, ref ComponentGetState args)
    {
        args.State = new PulverisBarrierControllerComponentState(GetNetEntitySet(ent.Comp.Relays), GetNetEntitySet(ent.Comp.Barriers));
    }

    private void OnControllerHandleState(Entity<PulverisBarrierControllerComponent> ent, ref ComponentHandleState args)
    {
        if (args.Current is not PulverisBarrierControllerComponentState cast)
            return;

        ent.Comp.Barriers = GetEntitySet(cast.Barriers);
        ent.Comp.Relays = GetEntitySet(cast.Relays);
        // all this to instantly update the UI.
        UpdateUI(ent);
    }

    private void OnUIOpened(Entity<PulverisBarrierControllerComponent> ent, ref BoundUIOpenedEvent args)
    {
        UpdateUI(ent);
    }

    public void SetData(Entity<PulverisBarrierControllerComponent> ent, HashSet<EntityUid> barriers, HashSet<EntityUid>? relays = null)
    {
        // only bother doing anything if there is an actual difference...
        if (barriers.SequenceEqual(ent.Comp.Barriers))
            return;

        ent.Comp.Barriers = barriers;

        if (relays?.SequenceEqual(ent.Comp.Relays) == false)
        {
            ent.Comp.Relays = relays;
        }

        Dirty(ent, ent.Comp);
    }

    protected virtual void UpdateUI(Entity<PulverisBarrierControllerComponent> controller)
    {
        // we ensure our numbers are accurate server-side.
        _ui.SetUiState(
            controller.Owner,
            PulverisBarrierControllerUiKey.Key,
            new PulverisBarrierControllerUserInterfaceState(
                controller.Comp.Barriers.Count,
                controller.Comp.Relays.Count
            )
        );
    }

}
