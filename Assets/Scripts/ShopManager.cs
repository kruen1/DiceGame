
//Этот файл отвечает за работу магазина
//А также в этом фале прописана работа с внутриигровой валютой

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class ShopManager : MonoBehaviour
{
    public TMP_Text coinsText;

    public Button redButton;
    public Button blueButton;
    public Button greenButton;
    public Button yellowButton;

    public TMP_Text redButtonText;
    public TMP_Text blueButtonText;
    public TMP_Text greenButtonText;
    public TMP_Text yellowButtonText;

    private void Start()
    {
        if (!PlayerPrefs.HasKey("OwnedDice_white"))
        {
            PlayerPrefs.SetInt("OwnedDice_white", 1);
        }

        UpdateCoins();
        UpdateButtons();
    }

    void UpdateCoins()
    {
        int coins = PlayerPrefs.GetInt("Coins", 0);
        coinsText.text = coins.ToString();
    }

    void UpdateButtons()
    {
        string selected = PlayerPrefs.GetString("SelectedDice", "white");

        UpdateButton("red", redButtonText, selected);
        UpdateButton("blue", blueButtonText, selected);
        UpdateButton("green", greenButtonText, selected);
        UpdateButton("yellow", yellowButtonText, selected);
    }

    void UpdateButton(string skin, TMP_Text buttonText, string selected)
    {
        int owned = PlayerPrefs.GetInt("OwnedDice_" + skin, 0);

        if (owned == 1)
        {
            if (skin == selected)
            {
                buttonText.text = "Выбрано";
            }
            else
            {
                buttonText.text = "Выбрать";
            }
        }
        else
        {
            int price = GetPrice(skin);
            buttonText.text = "Купить" + price;
        }
    }

    int GetPrice(string skin)
    {
        switch (skin)
        {
            case "red": return 80;
            case "blue": return 100;
            case "green": return 120;
            case "yellow": return 150;
        }
        return 0;
    }

    public void OnRedButton() { HandleSkin("red"); }
    public void OnBlueButton() { HandleSkin("blue"); }
    public void OnGreenButton() { HandleSkin("green"); }
    public void OnYellowButton() { HandleSkin("yellow"); }

    void HandleSkin(string skin)
    {
        int owned = PlayerPrefs.GetInt("OwnedDice_" + skin, 0);

        if (owned == 1)
        {
            PlayerPrefs.SetString("SelectedDice", skin);
        }
        else
        {
            BuySkin(skin);
        }

        PlayerPrefs.Save();
        UpdateCoins();
        UpdateButtons();
    }

    void BuySkin(string skin)
    {
        int price = GetPrice(skin);
        int coins = PlayerPrefs.GetInt("Coins", 0);

        if (coins >= price)
        {
            coins -= price;
            PlayerPrefs.SetInt("Coins", coins);
            PlayerPrefs.SetInt("OwnedDice_" + skin, 1);
        }
        else
        {
            Debug.Log("Недостаточно звёзд");
        }
    }

    public void ResetToDefault()
    {
        PlayerPrefs.SetString("SelectedDice", "white");
        PlayerPrefs.Save();
        UpdateButtons();
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}