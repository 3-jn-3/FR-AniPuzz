using Unity.Netcode;
using UnityEngine;

public class SqueezeAbility : Ability
{
    [SerializeField] float squeezeScale = 0.25f;   // change this in the Inspector
    [SerializeField] LayerMask obstacleLayers;    // set to Ground

    BoxCollider2D col;
    Rigidbody2D rb;
    Vector3 normalScale;
    bool wantsSqueeze, squeezed;

    void Awake()
    {
        col = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        normalScale = transform.localScale;
    }

    protected override void OnPressed()
    {
        Debug.Log("Squeeze: pressed");
        wantsSqueeze = true;
    }
    protected override void OnReleased() => wantsSqueeze = false;

    void FixedUpdate()
    {
        void FixedUpdate()
        {
            if (!IsOwner) return;
            if (wantsSqueeze && !squeezed) Debug.Log("Squeeze: shrinking now");
            // ...rest unchanged
        }

        if (wantsSqueeze && !squeezed)
        {
            SetScale(normalScale * squeezeScale);
            squeezed = true;
        }
        else if (!wantsSqueeze && squeezed && HasRoom())
        {
            SetScale(normalScale);
            squeezed = false;
        }

        if (IsActive.Value != squeezed) IsActive.Value = squeezed;   // drives the Ability animation
    }

    void SetScale(Vector3 newScale)
    {
        float oldBottom = col.bounds.min.y;
        transform.localScale = newScale;
        Physics2D.SyncTransforms();
        float shift = oldBottom - col.bounds.min.y;   // keeps his feet on the ground
        transform.position += new Vector3(0f, shift, 0f);
        rb.WakeUp();
    }

    bool HasRoom()
    {
        Vector2 center = (Vector2)transform.position + Vector2.Scale(col.offset, normalScale);
        Vector2 size = Vector2.Scale(col.size, normalScale) * 0.95f;
        return Physics2D.OverlapBox(center, size, 0f, obstacleLayers) == null;
    }


}