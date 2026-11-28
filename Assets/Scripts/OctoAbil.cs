using UnityEngine;

public class OctoAbil : Ability
{
    [SerializeField] float squeezeScale = 0.25f;
    [SerializeField] LayerMask obstacleLayers;   // Ground layer

    BoxCollider2D col;
    Vector3 normalScale;
    bool wantsSqueeze, squeezed;

    void Awake() { col = GetComponent<BoxCollider2D>(); normalScale = transform.localScale; }

    protected override void OnPressed() => wantsSqueeze = true;
    protected override void OnReleased() => wantsSqueeze = false;

    void FixedUpdate()
    {
        if (!IsOwner) return;
        if (wantsSqueeze && !squeezed) { transform.localScale = normalScale * squeezeScale; squeezed = true; }
        else if (!wantsSqueeze && squeezed && HasRoom()) { transform.localScale = normalScale; squeezed = false; }
        IsActive.Value = squeezed;
    }

    bool HasRoom()
    {
        Vector2 center = (Vector2)transform.position + Vector2.Scale(col.offset, normalScale);
        Vector2 size = Vector2.Scale(col.size, normalScale) * 0.95f;
        return Physics2D.OverlapBox(center, size, 0f, obstacleLayers) == null;
    }
}