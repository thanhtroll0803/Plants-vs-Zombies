using TMPro;
using UnityEngine;

public class Speed : BoosterEntry
{
    [field: SerializeField] private TextMeshProUGUI text;
    void OnEnable()
    {
        text.text = $"X {GameState.Ins.speedgame}";
    }
    public override void Use()
    {
        base.Use();
        if (GameState.Ins.speedgame > 0)
        {
            switch (GameState.Ins.speedgame)
            {
                case 1:
                    GameState.Ins.speedgame = 2;
                    break;
                case 2:
                    GameState.Ins.speedgame = 3;
                    break;
                case 3:
                    GameState.Ins.speedgame = 1;
                    break;
            }
            text.text = $"X {GameState.Ins.speedgame}";
        }
    }
}