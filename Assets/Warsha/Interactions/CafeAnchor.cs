using UnityEngine;
public sealed class CafeAnchor:MonoBehaviour{
    public enum Kind {SeatPoint,TablePoint,ComputerStation,OrderPoint,DoorInteraction,ActivityPoint,PlayerSpawnPoint}
    public Kind kind;
    public int stableId;
    public Transform cup;
}
