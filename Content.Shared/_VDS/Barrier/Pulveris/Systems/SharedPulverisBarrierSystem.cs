using System.Linq;
using Content.Shared.NodeContainer;
using Content.Shared.Power;
using Content.Shared.Power.Components;
using Content.Shared.Power.EntitySystems;
using Robust.Shared.Network;
using Robust.Shared.Timing;

namespace Content.Shared._VDS.Barrier.Pulveris.Systems;

public abstract class SharedPulverisBarrierSystem : EntitySystem
{
    [Dependency] private readonly INetManager _net = default!;

    [Dependency] private readonly IGameTiming _timing = default!;

    [Dependency] private readonly SharedBatterySystem _batterySystem = default!;
    [Dependency] private readonly SharedNodeContainerSystem _nodeContainerSystem = default!;

    private EntityQuery<NodeContainerComponent> _nodeContainerQuery;
    private EntityQuery<BatteryComponent> _batteryQuery;

    public override void Initialize()
    {
        base.Initialize();

        _nodeContainerQuery = GetEntityQuery<NodeContainerComponent>();
        _batteryQuery = GetEntityQuery<BatteryComponent>();

        SubscribeLocalEvent<PulverisBarrierComponent, PowerChangedEvent>(OnPowerChanged);
        SubscribeLocalEvent<PulverisBarrierComponent, AttemptPulverisBarrierDeactivateEvent>(
            OnAttemptPulverisBarrierDeactivate
        );
    }

    private void OnAttemptPulverisBarrierDeactivate(
        Entity<PulverisBarrierComponent> ent,
        ref AttemptPulverisBarrierDeactivateEvent args
    )
    {

        if (args.Cancelled)
            return;

        HandleInvalidBarrier(args.Barrier);
    }

    private void OnPowerChanged(Entity<PulverisBarrierComponent> ent, ref PowerChangedEvent args)
    {
        if (!ent.Comp.RequiresPower)
            return;

        if (!args.Powered)
        {
            if (TryTransferRelayPower(ent, 0.1f, out var _))
                return;

            var ev = new AttemptPulverisBarrierDeactivateEvent(ent);
            RaiseLocalEvent(ent, ref ev);
        }
    }

    public bool TryTransferRelayPower(Entity<PulverisBarrierComponent> ent, float percent, out float totalGain)
    {
        totalGain = 0f;

        if (ent.Comp.Relays.Count == 0 || !_batteryQuery.TryComp(ent, out var battery))
            return false;

        var desiredCharge = battery.MaxCharge * percent;
        var currentCharge = _batterySystem.GetCharge((ent, battery));
        var deficit = desiredCharge - currentCharge;
        var amountPerEntity = deficit / ent.Comp.Relays.Count;

        foreach (var relay in ent.Comp.Relays)
        {
            if (_batteryQuery.TryComp(relay, out var relayBattery))
            {
                var transfer = Math.Min(amountPerEntity, _batterySystem.GetCharge((relay, relayBattery)));
                _batterySystem.ChangeCharge((relay, relayBattery), -transfer);

                // keep track of how much we gain each loop instead of changing our own charge multiple times.
                totalGain += transfer;
            }
        }

        // only change our charge once.
        _batterySystem.ChangeCharge((ent, battery), totalGain);

        return totalGain > 0f;
    }

    public bool ProcessBarrier(Entity<PulverisBarrierComponent> barrier)
    {
        if (BarrierHasValidConnections(barrier))
            return true;

        HandleInvalidBarrier(barrier);
        return false;
    }

    public void HandleInvalidBarrier(Entity<PulverisBarrierComponent> barrier)
    {
        TryQueueDel(barrier);
    }

    public bool TryUpdateBarrierRelayOwners(Entity<PulverisBarrierComponent> barrier, HashSet<EntityUid> relays)
    {
        if (relays.SequenceEqual(barrier.Comp.Relays))
            return false;

        barrier.Comp.Relays = relays;
        return true;
    }

    public bool BarrierHasRelay(Entity<PulverisBarrierComponent> barrier)
    {
        if (!barrier.Comp.RequiresRelay)
            return true;

        return barrier.Comp.Relays.Count != 0;
    }

    public virtual bool BarrierHasValidConnections(Entity<PulverisBarrierComponent> barrier)
    {
        // handled in server
        return true;
    }
}
