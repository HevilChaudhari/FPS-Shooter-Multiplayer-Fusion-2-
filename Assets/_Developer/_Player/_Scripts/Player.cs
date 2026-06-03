using Fusion;
using UnityEngine;

public class Player : NetworkBehaviour
{
    [SerializeField] private float m_MoveSpeed = 5f;
    [SerializeField] private float m_SprintMoveSpeed = 10f;
    [SerializeField] private float m_RotationSpeed = 720f;
    [SerializeField] private float m_JumpHeight = 1.5f;
    [SerializeField] private float m_GravityScale = 1f;

    [SerializeField] private NetworkCharacterController m_NetworkCharacterController;

    private bool _previousJump;

    public override void FixedUpdateNetwork()
    {
        if (GetInput(out NetworkInputData inputData))
        {
            HandleJump(inputData);
            HandleMovement(inputData);
            HandleFire(inputData);
            HandleAim(inputData);
        }
    }

    public override void Spawned()
    {
        if (HasInputAuthority)
        {
            Camera.main.transform.localPosition = Vector3.zero;
            Camera.main.transform.localRotation = Quaternion.identity;
        }
    }

    private void HandleAim(NetworkInputData inputData)
    {
        
    }

    private void HandleFire(NetworkInputData inputData)
    {
        
    }

    private void HandleJump(NetworkInputData inputData)
    {
        bool jumpPressedThisFrame = inputData.Jump && !_previousJump;

        if (m_NetworkCharacterController.Grounded && jumpPressedThisFrame)
        {
            float impulse = Mathf.Sqrt(-2f * m_NetworkCharacterController.gravity * m_JumpHeight);
            m_NetworkCharacterController.Jump(false, impulse);
        }

        _previousJump = inputData.Jump;
    }

    private void HandleMovement(NetworkInputData inputData)
    {
        Vector3 move = new Vector3(
            inputData.MoveDirection.x,
            0,
            inputData.MoveDirection.y);

        move = Vector3.ClampMagnitude(move, 1f);

        m_NetworkCharacterController.Move(move);
    }
}
