using Unity.Netcode;
using UnityEngine;

public class PlayerAnimator : NetworkBehaviour
{
    Animator anim;
    SpriteRenderer sr;
    BoxCollider2D col;
    Vector3 lastPos;

    void Awake()
    {
        PlayerCharacter pc;
        anim = GetComponentInChildren<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();
    }

    public override void OnNetworkSpawn() => lastPos = transform.position;

    void LateUpdate()
    {
        if (anim == null || anim.runtimeAnimatorController == null) return;

        // works on every client: watch how far the player actually moved
        float vx = (transform.position.x - lastPos.x) / Mathf.Max(Time.deltaTime, 0.0001f);
        lastPos = transform.position;

        var abilities = GetComponents<Ability>();
        bool abilityOn = false;
        foreach (var a in abilities)
            if (a.enabled && a.IsActive.Value) abilityOn = true;
        anim.SetBool("Ability", abilityOn);

        if (Mathf.Abs(vx) > 0.1f) sr.flipX = vx < 0;   // assumes the art faces right
    }
}