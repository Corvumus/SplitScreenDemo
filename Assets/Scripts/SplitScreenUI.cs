using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SplitScreenUI : MonoBehaviour
{
    [SerializeField] private Image horizontalBorder;
    [SerializeField] private Image verticalBorder;
    [SerializeField] private Image screen4Block;

    public void OnPlayerJoined(PlayerInput _)
    {
        UpdateUI();
    }

    public void OnPlayerLeft(PlayerInput _)
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        int playerCount = PlayerInput.all.Count;

        if (playerCount >= 2)
            verticalBorder.gameObject.SetActive(true);
        else verticalBorder.gameObject.SetActive(false);

        if (playerCount > 2)
            horizontalBorder.gameObject.SetActive(true);
        else horizontalBorder.gameObject.SetActive(false);

        if (playerCount == 3)
            screen4Block.gameObject.SetActive(true);
        else screen4Block.gameObject.SetActive(false);
    }
}
