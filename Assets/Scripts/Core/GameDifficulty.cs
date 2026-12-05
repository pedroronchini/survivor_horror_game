using UnityEngine;

public class GameDifficulty : MonoBehaviour
{
    [Header("Dificuldade")]
    [Tooltip("Dificuldade ativa. Fixa durante o jogo (o menu principal define a dificuldade).")]
    [SerializeField] private DifficultySettings current;

    public bool IncludesExtraItems => current != null && current.IncludesExtraItems;
}
