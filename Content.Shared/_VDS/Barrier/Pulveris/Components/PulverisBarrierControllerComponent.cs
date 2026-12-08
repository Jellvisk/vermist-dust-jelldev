using Content.Shared._VDS.Barrier.Pulveris.Components;
using Content.Shared._VDS.Barrier.Pulveris.Systems;
using Robust.Shared.GameStates;
using Robust.Shared.Serialization;

namespace Content.Shared._VDS.Barrier;

[RegisterComponent, NetworkedComponent]
[Access(typeof(SharedPulverisBarrierControllerSystem))]
public sealed partial class PulverisBarrierControllerComponent : Component
{
    [DataField]
    public HashSet<EntityUid> Relays = [];

    [DataField]
    public HashSet<EntityUid> Barriers = [];
}

[Serializable, NetSerializable]
public sealed class PulverisBarrierControllerComponentState(
    HashSet<NetEntity> relays,
    HashSet<NetEntity> barriers) : ComponentState
{
    // i'm not smart enough to tell you why these have to be NetEntity instead of EntityUid.
    // if I had to guess, because componentState is handled on the server (is it)? idk.
    public readonly HashSet<NetEntity> Relays = relays;
    public readonly HashSet<NetEntity> Barriers = barriers;
}

[Serializable, NetSerializable]
public enum PulverisBarrierControllerUiKey : byte
{
    Key,
}

[Serializable, NetSerializable]
public sealed class PulverisBarrierControllerUserInterfaceState(int barrierCount, int relayCount)
    : BoundUserInterfaceState
{
    public int BarrierCount = barrierCount;
    public int RelayCount = relayCount;
}

[Serializable, NetSerializable]
public sealed class PulverisBarrierControllerToggleButtonPressedEvent : BoundUserInterfaceMessage { }
