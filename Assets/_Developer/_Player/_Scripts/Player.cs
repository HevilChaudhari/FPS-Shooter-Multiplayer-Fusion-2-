using Fusion;
using UnityEngine;

public class Player : NetworkBehaviour
{
    [Networked]
    public int Health { get; set; } = 100;


    [SerializeField] private float m_MoveSpeed = 5f;
    [SerializeField] private float m_SprintMoveSpeed = 10f;
    [SerializeField] private float m_RotationSpeed = 720f;
    [SerializeField] private float m_JumpHeight = 1.5f;
    [SerializeField] private float m_GravityScale = 1f;
    [SerializeField] private float m_MouseSensitivity = 0.1f;

    [SerializeField] private Transform m_BarrelPoint;

    [Header("Bullet Tracer")]
    [SerializeField] private BulletTracer m_BulletTracerPrefab;


    private float _pitch;

    [SerializeField] private NetworkCharacterController m_NetworkCharacterController;

    [SerializeField] private Camera m_PlayerCamera;

    private NetworkButtons _previousButtons;

    private void Awake()
    {
        if (m_PlayerCamera == null)
        {
            Debug.LogError($"Missing PlayerCamera on '{name}'. Assign the camera in the Player prefab.", this);
        }

        if (m_NetworkCharacterController == null)
        {
            Debug.LogError($"Missing NetworkCharacterController on '{name}'. Assign the controller in the Player prefab.", this);
        }
    }

    public override void FixedUpdateNetwork()
    {

        if (!GetInput(out NetworkInputData inputData))
            return;

            HandleJump(inputData);
            HandleLook(inputData);
            HandleMovement(inputData);
            HandleFire(inputData);
            HandleAim(inputData);
            HandleSprint(inputData);

            _previousButtons = inputData.Buttons;
    }

    private void HandleLook(NetworkInputData inputData)
    {
        Vector2 look = inputData.LookDirection;

        // Yaw (left/right)
        transform.Rotate(
            Vector3.up,
            look.x * m_MouseSensitivity);

        // Pitch (up/down)
        _pitch -= look.y * m_MouseSensitivity;
        _pitch = Mathf.Clamp(_pitch, -80f, 80f);

        m_PlayerCamera.transform.localRotation =
            Quaternion.Euler(_pitch, 0f, 0f);
    }

    private void HandleSprint(NetworkInputData inputData)
    {
        if(inputData.Buttons.IsSet(PlayerButtons.Sprint))
        {
            if(HasInputAuthority)
                Debug.Log("Sprinting");
            m_NetworkCharacterController.maxSpeed = m_SprintMoveSpeed;
        }
        else
        {
            m_NetworkCharacterController.maxSpeed = m_MoveSpeed;
        }
    }

    public override void Spawned()
    {
        if (HasInputAuthority) 
        {
            m_PlayerCamera.transform.localPosition = Vector3.zero;
            m_PlayerCamera.transform.localRotation = Quaternion.identity;
        }

        

        AudioListener listener = m_PlayerCamera.GetComponent<AudioListener>();

        if (listener != null)
        {
            listener.enabled = HasInputAuthority;
        }

        m_PlayerCamera.enabled = HasInputAuthority;
    }

    private void HandleAim(NetworkInputData inputData)
    {
        
    }

    private void HandleFire(NetworkInputData inputData)
    {
        NetworkButtons pressed = inputData.Buttons.GetPressed(_previousButtons);

        if (!pressed.IsSet(PlayerButtons.Fire))
            return;

        Ray ray = m_PlayerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        Debug.DrawRay(
        ray.origin,
        ray.direction * 100f,
        Color.red,
        1f);


        Vector3 hitPoint = Vector3.zero;

        if (Runner.LagCompensation.Raycast(
                ray.origin,
                ray.direction,
                100f,
                Object.InputAuthority,
                out var hit))
        {
            Player player = hit.GameObject.GetComponentInParent<Player>();

            hitPoint = hit.Point;

            if (player != null && player != this)
            {
                player.TakeDamage(25);

                if (Runner.IsForward)
                    Debug.Log($"Hit {player.Object.Id}");
            }
            else 
            {
                if (Runner.IsForward)
                    Debug.Log($"Hit something else {hit.GameObject.name}");
            }
        }
        else
        {
            if (Runner.IsForward)
                Debug.Log("Missed");

            hitPoint = hitPoint = ray.origin + ray.direction * 1000f;
        }

        if (HasStateAuthority)
        {
            RPC_SpawnTracer(
                m_BarrelPoint.position,
                hitPoint);
        }
    }

    private void HandleJump(NetworkInputData inputData)
    {
        NetworkButtons pressed = inputData.Buttons.GetPressed(_previousButtons);

        if (pressed.IsSet(PlayerButtons.Jump))
        {
            if (m_NetworkCharacterController.Grounded)
            {
                float impulse = Mathf.Sqrt(
                    -2f * m_NetworkCharacterController.gravity * m_JumpHeight);

                m_NetworkCharacterController.Jump(false, impulse);
            }
        }
    }

    private void HandleMovement(NetworkInputData inputData)
    {
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        Vector3 move =
            forward * inputData.MoveDirection.y +
            right * inputData.MoveDirection.x;

        m_NetworkCharacterController.Move(move);
    }

    public void TakeDamage(int damage)
    {
        if (!HasStateAuthority)
            return;

        Health -= damage;

        Debug.Log($"{Object.Id} Health: {Health}");

        if (Health <= 0)
        {
            Debug.Log($"{Object.Id} Died");
            Die();
        }
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_SpawnTracer(
    Vector3 startPos,
    Vector3 endPos)
    {
        BulletTracer tracer =
            Instantiate(
                m_BulletTracerPrefab,
                startPos,
                Quaternion.identity);

        tracer.Initialize(
            endPos,
            300f);
    }

    private void Die()
    {
        if (!HasStateAuthority)
            return;

        Runner.Despawn(Object);
    }
}
