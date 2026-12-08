using Content.Server.NodeContainer.EntitySystems;
using Content.Shared._VDS.Barrier;
using Content.Shared._VDS.Barrier.Pulveris.Components;
using Content.Shared._VDS.Barrier.Pulveris.Systems;
using Content.Shared.NodeContainer;
using Robust.Server.GameObjects;
using Robust.Shared.GameStates;
using SQLitePCL;

namespace Content.Server._VDS.Barrier.Pulveris.Systems;

public sealed class PulverisBarrierControllerSystem : SharedPulverisBarrierControllerSystem
{
    private const string NodeNameBarrier = "barrier";

    [Dependency] private readonly SharedPulverisBarrierRelaySystem _barrierRelaySystem = default!;
    [Dependency] private readonly NodeContainerSystem _nodeContainerSystem = default!;
    [Dependency] private readonly UserInterfaceSystem _ui = default!;

    private EntityQuery<PulverisBarrierRelayComponent> _barrierRelayQuery;
    private EntityQuery<NodeContainerComponent> _nodeContainerQuery;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<PulverisBarrierControllerComponent, PulverisBarrierControllerToggleButtonPressedEvent>(
            OnToggleButtonPressed
        );

        _barrierRelayQuery = GetEntityQuery<PulverisBarrierRelayComponent>();
        _nodeContainerQuery = GetEntityQuery<NodeContainerComponent>();
    }

    private void OnToggleButtonPressed(
        Entity<PulverisBarrierControllerComponent> ent,
        ref PulverisBarrierControllerToggleButtonPressedEvent args
    )
    {
        TryToggleController(ent);
    }

    public bool TryToggleController(
        Entity<PulverisBarrierControllerComponent> controller,
        PulverisBarrierRelayComponent? relayComp = null
    )
    {
        if (!_barrierRelayQuery.Resolve(controller, ref relayComp))
            return false;

        if (!_barrierRelaySystem.TryGetLinkAhead((controller, relayComp), out var targetUid, out var targetComp))
        {
            return false;
        }

        _barrierRelaySystem.Link((controller, relayComp), (targetUid, targetComp));

        return true;
    }

    private PulverisBarrierNodeGroup? GetNodeGroup(EntityUid uid)
    {
        NodeContainerComponent? nodeContainer = null;
        if (!_nodeContainerQuery.Resolve(uid, ref nodeContainer))
            return null;

        if (!nodeContainer.Nodes.TryGetValue(NodeNameBarrier, out var node))
            return null;

        if (node.NodeGroup is not PulverisBarrierNodeGroup nodeGroup)
            return null;

        return nodeGroup;
    }

    protected override void UpdateUI(Entity<PulverisBarrierControllerComponent> controller)
    {
        var group = GetNodeGroup(controller);

        if (group is not null)
        {
            SetData(controller, group.Barriers, group.Relays);
        }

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
