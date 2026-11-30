using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class LobbyUI : MonoBehaviour
{
    [SerializeField] LobbyManager lobby;
    [SerializeField] TMP_Text countText;
    [SerializeField] Button[] animalButtons;   // 4: Octopus, Bull, Frog, Raccoon
    [SerializeField] TMP_Text[] animalLabels;  // text on each button
    [SerializeField] Button startButton;       // host only

    string[] names = { "Octopus", "Bull", "Frog", "Raccoon" };

    void Start()
    {
        for (int i = 0; i < animalButtons.Length; i++)
        {
            int index = i;
            animalButtons[i].onClick.AddListener(() =>
            {
                var nm = NetworkManager.Singleton;
                if (nm == null || !nm.IsConnectedClient || lobby == null || !lobby.IsSpawned)
                    return;

                lobby.ChooseAnimalRpc(index);
            });
        }
    }

    void Update()
    {
        var nm = NetworkManager.Singleton;
        bool live = nm != null && nm.IsConnectedClient && lobby != null && lobby.IsSpawned && lobby.Taken.Count == 4;

        if (!live)
        {
            countText.text = "Not connected";
            startButton.gameObject.SetActive(false);
            return;
        }

        countText.text = $"Players: {lobby.PlayerCount.Value}/4";

        for (int i = 0; i < 4; i++)
        {
            long owner = lobby.Taken[i];
            bool mine = owner == (long)nm.LocalClientId;
            bool free = owner == -1;
            animalLabels[i].text = free ? names[i] : mine ? names[i] + " (You)" : names[i] + " (Taken)";
            animalButtons[i].interactable = free || mine;
        }

        startButton.gameObject.SetActive(nm.IsServer);
        startButton.interactable = lobby.CanStart();
    }
}