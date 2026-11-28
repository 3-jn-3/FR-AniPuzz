using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "Game/Character")]
public class CharacterData : ScriptableObject
{
    public Sprite sprite;
    public float speed = 5f;
    public RuntimeAnimatorController animator;
}