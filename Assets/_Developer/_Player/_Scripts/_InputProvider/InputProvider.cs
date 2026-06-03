using Fusion;
using Fusion.Sockets;
using System;
using System.Collections.Generic;
using UnityEngine;

public class InputProvider : MonoBehaviour , INetworkRunnerCallbacks
{
    private Player_InputAction _playerInputAction;

    private void Awake()
    {
        _playerInputAction = new Player_InputAction();
        _playerInputAction.Movement.Enable();
        _playerInputAction.Action.Enable();
    }


    public void OnInput(NetworkRunner runner, NetworkInput input)
    {
        NetworkInputData data = new();

        data.MoveDirection =
            _playerInputAction.Movement.WASD.ReadValue<Vector2>();

        data.Jump =
            _playerInputAction.Movement.Jump.IsPressed();

        data.Fire = _playerInputAction.Action.Fire.IsPressed();

        data.Aim = _playerInputAction.Action.Aim.IsPressed();

        data.Reload = _playerInputAction.Action.Reload.IsPressed();

        data.Sprint = _playerInputAction.Movement.Sprint.IsPressed();

        input.Set(data);
    }

    public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
    {
        
    }

    public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token)
    {
        
    }

    public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data)
    {
        
    }

    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
    {
        
    }

    public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken)
    {
        
    }


    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input)
    {
        
    }

    public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
    {
        
    }

    public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
    {
        
    }

    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        
    }

    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
    {
        
    }

    public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress)
    {
        
    }

    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data)
    {
        
    }

    public void OnSceneLoadDone(NetworkRunner runner)
    {
        
    }

    public void OnSceneLoadStart(NetworkRunner runner)
    {
        
    }

    public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
    {
        
    }

    public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
    {
        
    }

    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message)
    {
        
    }

    public void OnConnectedToServer(NetworkRunner runner)
    {
        
    }
}
