using UnityEngine;
using Fusion;

public struct NetworkInputData : INetworkInput
{
    public Vector2 MoveDirection;

    public NetworkBool Sprint;


    public NetworkBool Jump;
    public NetworkBool Fire;
    public NetworkBool Aim;
    public NetworkBool Reload;
}
