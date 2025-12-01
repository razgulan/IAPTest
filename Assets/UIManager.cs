using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI PlayerGoldText;
    public Button IncreaseGoldButton;
    public Button SaveButton;
    public Button LoadButton;

    private GameData Data => GameManager.Instance.Data;

    private async void Start()
    {
        // Buton eventleri
        SaveButton.onClick.AddListener(OnSaveButtonClicked);
        LoadButton.onClick.AddListener(OnLoadButtonClicked);
        IncreaseGoldButton.onClick.AddListener(OnIncreaseGoldButtonClicked);

        // GameManager'ın Cloud'dan load işini bitirmesini bekle
        if (GameManager.Instance != null && GameManager.Instance.LoadTask != null)
            await GameManager.Instance.LoadTask;

        // Artık Data dolu, gold'u ekrana yaz
        RefreshGoldText();
    }

    private void RefreshGoldText()
    {
        PlayerGoldText.text = Data.gold.ToString();
    }

    private void OnIncreaseGoldButtonClicked()
    {
        // Örnek: her tıklamada +10 gold
        Data.gold += 10;
        RefreshGoldText();
    }

    private async void OnSaveButtonClicked()
    {
        SaveButton.interactable = false;

        if (GameManager.Instance != null)
            await GameManager.Instance.SaveAsync();

        SaveButton.interactable = true;
    }

    private async void OnLoadButtonClicked()
    {
        LoadButton.interactable = false;

        if (GameManager.Instance != null)
            await GameManager.Instance.ReloadFromCloudAsync();

        RefreshGoldText();
        LoadButton.interactable = true;
    }
}