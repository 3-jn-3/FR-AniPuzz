using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class FrogAbil : Ability
{
    [SerializeField] float maxRange = 8f, reelSpeed = 3f;
    [SerializeField] LayerMask surfaceLayers;    // everything except the Player layer
    [SerializeField] LineRenderer line;

    NetworkVariable<bool> grappling = new NetworkVariable<bool>(false,
        NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    NetworkVariable<Vector2> anchor = new NetworkVariable<Vector2>(default,
        NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    DistanceJoint2D joint;

    protected override void OnPressed()
    {
        Vector2 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 dir = (mouse - (Vector2)transform.position).normalized;
        var hit = Physics2D.Raycast(transform.position, dir, maxRange, surfaceLayers);
        if (hit.collider == null) return;

        joint = gameObject.AddComponent<DistanceJoint2D>();
        joint.autoConfigureConnectedAnchor = false;
        joint.connectedAnchor = hit.point;
        joint.distance = hit.distance;
        joint.maxDistanceOnly = true;

        anchor.Value = hit.point;
        grappling.Value = true;
        player.movementLocked = true;   // lets the swing physics work
    }

    protected override void OnReleased() => Detach();

    void Detach()
    {
        if (joint != null) Destroy(joint);
        if (IsOwner) grappling.Value = false;
        player.movementLocked = false;
    }

    void FixedUpdate()
    {
        if (!IsOwner || joint == null) return;
        joint.distance = Mathf.Max(1f, joint.distance - reelSpeed * Time.fixedDeltaTime); // reel in
    }

    void Update()   // runs on every client so everyone sees the tongue
    {
        if (IsOwner) IsActive.Value = grappling.Value;
        line.enabled = grappling.Value;
        if (!grappling.Value) return;
        line.SetPosition(0, transform.position);
        line.SetPosition(1, anchor.Value);
    }
}