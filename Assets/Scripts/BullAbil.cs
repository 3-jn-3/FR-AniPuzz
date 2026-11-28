using Unity.Netcode;
using UnityEngine;

public class BullAbil : Ability
{
    [SerializeField] float dashSpeed = 20f, dashTime = 0.25f, cooldown = 1f;
    Rigidbody2D rb;
    bool dashing; float dashEnd, nextDash, dir;

    void Awake() => rb = GetComponent<Rigidbody2D>();

    protected override void OnPressed()
    {
        if (Time.time < nextDash) return;
        dashing = true;
        dir = player.Facing;
        dashEnd = Time.time + dashTime;
        nextDash = Time.time + cooldown;
        player.movementLocked = true;
    }

    void FixedUpdate()
    {
        if (IsOwner) IsActive.Value = dashing;
        if (!IsOwner || !dashing) return;
        if (Time.time >= dashEnd) { dashing = false; player.movementLocked = false; return; }
        rb.linearVelocity = new Vector2(dir * dashSpeed, 0f);
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (!IsOwner || !dashing) return;
        var wall = c.collider.GetComponentInParent<BreakableWall>();
        if (wall != null) BreakWallRpc(wall.GetComponent<NetworkObject>());
    }

    [Rpc(SendTo.Server)]
    void BreakWallRpc(NetworkObjectReference wallRef)
    {
        if (wallRef.TryGet(out NetworkObject wall))
            wall.Despawn();   // removes it on every client
    }
}