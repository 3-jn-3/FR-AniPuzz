using Unity.Netcode;

public abstract class Ability : NetworkBehaviour
{
    public NetworkVariable<bool> IsActive = new NetworkVariable<bool>(false,
        NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    protected PlayerController player;

    public override void OnNetworkSpawn()
    {
        player = GetComponent<PlayerController>();
        if (IsOwner)
        {
            player.AbilityPressed += HandlePressed;
            player.AbilityReleased += HandleReleased;
        }
    }

    public override void OnNetworkDespawn()
    {
        if (player == null) return;
        player.AbilityPressed -= HandlePressed;
        player.AbilityReleased -= HandleReleased;
    }

    void HandlePressed() { if (enabled) OnPressed(); }
    void HandleReleased() { if (enabled) OnReleased(); }

    protected virtual void OnPressed() { }
    protected virtual void OnReleased() { }
}