using UnityEngine;

[CreateAssetMenu(fileName = "Difficulty", menuName = "Game/Difficulty")]
public class DifficultySettings : ScriptableObject
{
    [Header("Itens")]
    [Tooltip("Itens marcados como 'só no Fácil' aparecem nesta dificuldade.")]
    [SerializeField] private bool includesExtraItems;

    public bool IncludesExtraItems => includesExtraItems;
}
