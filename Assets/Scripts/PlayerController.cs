using System;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : NetworkBehaviour
{

    public static bool LocalPaused;
    public float speed = 5f;
    public float jumpForce = 10f;
    [SerializeField] LayerMask groundLayers;
    public bool movementLocked;
    public float Facing { get; private set; } = 1f;

    public event Action AbilityPressed, AbilityReleased;

    // spawn position, set by the server before spawning
    public NetworkVariable<Vector3> SpawnPos = new NetworkVariable<Vector3>();
    Vector3 pendingSpawn;
    public void SetSpawnServer(Vector3 p) => pendingSpawn = p;   // call BEFORE SpawnAsPlayerObject

    Rigidbody2D rb;
    BoxCollider2D col;
    InputAction move, jump, ability;
    bool jumpQueued;

    public override void OnNetworkSpawn()
    {
        LocalPaused = false;

        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();

        if (IsServer) SpawnPos.Value = pendingSpawn;
        if (!IsOwner) return;

        move = new InputAction("Move");
        move.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a").With("Positive", "<Keyboard>/d");
        move.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/leftArrow").With("Positive", "<Keyboard>/rightArrow");
        move.AddBinding("<Gamepad>/leftStick/x");

        jump = new InputAction("Jump");
        jump.AddBinding("<Keyboard>/space");
        jump.AddBinding("<Keyboard>/w");
        jump.AddBinding("<Gamepad>/buttonSouth");

        ability = new InputAction("Ability");
        ability.AddBinding("<Keyboard>/leftShift");
        ability.AddBinding("<Keyboard>/e");
        ability.AddBinding("<Gamepad>/buttonWest");
        ability.started += OnAbilityStarted;
        ability.canceled += OnAbilityCanceled;

        move.Enable(); jump.Enable(); ability.Enable();

        // the owner may spawn before SpawnPos arrives, so wait for it if needed
        if (SpawnPos.Value != Vector3.zero) GoToSpawn();
        else SpawnPos.OnValueChanged += OnSpawnPosChanged;
    }

    public override void OnNetworkDespawn()
    {
        SpawnPos.OnValueChanged -= OnSpawnPosChanged;
        if (ability != null)
        {
            ability.started -= OnAbilityStarted;
            ability.canceled -= OnAbilityCanceled;
        }
        move?.Dispose(); jump?.Dispose(); ability?.Dispose();
    }

    void OnAbilityStarted(InputAction.CallbackContext c)
    {
        if (LocalPaused) return;
        AbilityPressed?.Invoke();
    }
    void OnAbilityCanceled(InputAction.CallbackContext c) => AbilityReleased?.Invoke(); // always allow release

    void OnSpawnPosChanged(Vector3 oldValue, Vector3 newValue) => GoToSpawn();

    void GoToSpawn()
    {
        var nt = GetComponent<NetworkTransform>();
        if (nt.CanCommitToTransform)
            nt.Teleport(SpawnPos.Value, Quaternion.identity, transform.localScale);
        rb.linearVelocity = Vector2.zero;
    }

    void Update()
    {
        if (!IsOwner) return;
        if (LocalPaused) { jumpQueued = false; return; }
        if (jump.WasPressedThisFrame()) jumpQueued = true;
    }

    void LateUpdate()   // camera follows your own player
    {
        if (!IsOwner || Camera.main == null) return;
        var p = Camera.main.transform.position;
        Vector3 target = new Vector3(transform.position.x, transform.position.y, p.z);
        Camera.main.transform.position = Vector3.Lerp(p, target, 8f * Time.deltaTime);
    }

    bool IsGrounded() =>
        Physics2D.BoxCast(col.bounds.center, col.bounds.size, 0f, Vector2.down, 0.05f, groundLayers).collider != null;

    void FixedUpdate()
    {
        if (!IsOwner) return;

        // safety net: if you fall out of the world, go back to spawn
        if (transform.position.y < -30f) { GoToSpawn(); return; }

        if (LocalPaused)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);  // stop walking, keep gravity
            jumpQueued = false;
            return;
        }

        if (movementLocked) { jumpQueued = false; return; }

        float x = move.ReadValue<float>();
        if (Mathf.Abs(x) > 0.1f) Facing = Mathf.Sign(x);
        rb.linearVelocity = new Vector2(x * speed, rb.linearVelocity.y);

        if (jumpQueued && IsGrounded())
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        jumpQueued = false;
    }
}