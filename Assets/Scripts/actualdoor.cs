using Unity.Netcode;
using UnityEngine;

public class actualdoor : NetworkBehaviour
{
    [SerializeField] PressurePlate[] plates;
    [SerializeField] bool stayOpen = true;   // false = closes again if someone steps off

    NetworkVariable<bool> open = new NetworkVariable<bool>(false);
    SpriteRenderer sr;
    Collider2D col;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    public override void OnNetworkSpawn()
    {
        open.OnValueChanged += OnChanged;
        Apply(open.Value);
    }

    public override void OnNetworkDespawn() => open.OnValueChanged -= OnChanged;

    void OnChanged(bool oldValue, bool newValue) => Apply(newValue);

    void Apply(bool isOpen)
    {
        if (sr != null) sr.enabled = !isOpen;
        if (col != null) col.enabled = !isOpen;
    }

    void Update()
    {
        if (!IsServer) return;
        if (open.Value && stayOpen) return;

        bool all = plates.Length > 0;
        foreach (var p in plates)
            if (!p.Pressed.Value) { all = false; break; }

        if (open.Value != all) open.Value = all;
    }
}