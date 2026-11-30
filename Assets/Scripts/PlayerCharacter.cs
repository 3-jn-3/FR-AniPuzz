using Unity.Netcode;
using UnityEngine;

public class PlayerCharacter : NetworkBehaviour
{
    [SerializeField] CharacterData[] characters;  // order: Octopus, Bull, Frog, Raccoon
    [SerializeField] Ability[] abilities;         // same order

    NetworkVariable<int> characterIndex = new NetworkVariable<int>(-1);
    int pendingIndex = -1;   // plain field, safe to set before the object spawns

    // LevelSpawner calls this BEFORE SpawnAsPlayerObject
    public void SetCharacterServer(int index) => pendingIndex = index;

    public override void OnNetworkSpawn()
    {
        characterIndex.OnValueChanged += OnIndexChanged;
        if (IsServer) characterIndex.Value = pendingIndex;
        if (characterIndex.Value >= 0) Apply(characterIndex.Value);
    }

    public override void OnNetworkDespawn()
    {
        characterIndex.OnValueChanged -= OnIndexChanged;
    }

    void OnIndexChanged(int oldValue, int newValue)
    {
        if (newValue >= 0) Apply(newValue);
    }

    void Apply(int i)
    {
        if (i < 0 || i >= characters.Length) return;
        var data = characters[i];

        var sr = GetComponentInChildren<SpriteRenderer>();
        sr.sprite = data.sprite;

        var anim = GetComponentInChildren<Animator>();
        if (anim != null && data.animator != null)
            anim.runtimeAnimatorController = data.animator;

        GetComponent<PlayerController>().speed = data.speed;

        GetComponent<PlayerController>().speed = data.speed;
        GetComponent<PlayerController>().jumpForce = data.jumpForce;

        for (int a = 0; a < abilities.Length; a++)
            abilities[a].enabled = (a == i);
    }
}