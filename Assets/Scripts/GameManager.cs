
//Этот файл отвечает за сеанс игры


using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public TMP_Text leftNameText;
    public TMP_Text rightNameText;

    public TMP_Text leftHPText;
    public TMP_Text rightHPText;

    public TMP_Text leftDiceText;
    public TMP_Text rightDiceText;

    public Image leftPanel;
    public Image rightPanel;

    public Image diceImage;

    public Button rollButton;

    public TMP_Text winText;

    public GameObject rewardPanel;
    public TMP_Text rewardText;

    public GameObject restartButton;
    public GameObject menuButton;

    public Color activeColor = Color.green;
    public Color inactiveColor = Color.gray;

    public Sprite[] whiteDice;
    public Sprite[] redDice;
    public Sprite[] blueDice;
    public Sprite[] greenDice;
    public Sprite[] yellowDice;

    private Sprite[] currentDice;

    private int leftHP = 50;
    private int rightHP = 50;

    private bool isLeftTurn = true;
    private bool isRolling = false;
    private bool isGameOver = false;
    private bool rewardGiven = false;

    public float turnDelay = 2f;

    private Coroutine clearCoroutine;
    private Coroutine turnCoroutine;

    void Start()
    {
        if (!PlayerPrefs.HasKey("OwnedDice_white"))
            PlayerPrefs.SetInt("OwnedDice_white", 1);

        if (!PlayerPrefs.HasKey("SelectedDice"))
            PlayerPrefs.SetString("SelectedDice", "white");

        LoadPlayerNames();
        LoadSelectedSkin();

        UpdateHP();
        UpdateTurnVisual();

        winText.text = "";

        if (rewardPanel != null)
            rewardPanel.SetActive(false);

        restartButton.SetActive(false);
        menuButton.SetActive(false);
    }

    void LoadSelectedSkin()
    {
        string skin = PlayerPrefs.GetString("SelectedDice", "white");

        switch (skin)
        {
            case "red": currentDice = redDice; break;
            case "blue": currentDice = blueDice; break;
            case "green": currentDice = greenDice; break;
            case "yellow": currentDice = yellowDice; break;
            default: currentDice = whiteDice; break;
        }

        if (currentDice == null || currentDice.Length < 6)
            currentDice = whiteDice;

        diceImage.sprite = currentDice[0];
    }

    public void RollDice()
    {
        if (isRolling || isGameOver)
            return;

        isRolling = true;
        rollButton.interactable = false;

        int roll = Random.Range(1, 7);

        ClearDiceText();

        diceImage.sprite = currentDice[roll - 1];

        if (isLeftTurn)
        {
            rightHP -= roll;
            leftDiceText.text = roll.ToString();
        }
        else
        {
            leftHP -= roll;
            rightDiceText.text = roll.ToString();
        }

        UpdateHP();
        CheckWin();

        if (clearCoroutine != null)
            StopCoroutine(clearCoroutine);

        clearCoroutine = StartCoroutine(ClearDiceAfterDelay());

        if (turnCoroutine != null)
            StopCoroutine(turnCoroutine);

        turnCoroutine = StartCoroutine(SwitchTurnWithDelay());
    }

    void LoadPlayerNames()
    {
        leftNameText.text = PlayerPrefs.GetString("LeftName", "Player 1");
        rightNameText.text = PlayerPrefs.GetString("RightName", "Player 2");
    }

    void UpdateHP()
    {
        leftHPText.text = "HP: " + leftHP;
        rightHPText.text = "HP: " + rightHP;
    }

    IEnumerator ClearDiceAfterDelay()
    {
        yield return new WaitForSeconds(turnDelay);
        ClearDiceText();
    }

    void ClearDiceText()
    {
        leftDiceText.text = "";
        rightDiceText.text = "";
    }

    IEnumerator SwitchTurnWithDelay()
    {
        yield return new WaitForSeconds(turnDelay);

        if (isGameOver)
            yield break;

        isLeftTurn = !isLeftTurn;
        UpdateTurnVisual();

        isRolling = false;
        rollButton.interactable = true;
    }

    void UpdateTurnVisual()
    {
        leftPanel.color = isLeftTurn ? activeColor : inactiveColor;
        rightPanel.color = isLeftTurn ? inactiveColor : activeColor;
    }

    void CheckWin()
    {
        if (leftHP <= 0)
            EndGame(rightNameText.text);
        else if (rightHP <= 0)
            EndGame(leftNameText.text);
    }

    void EndGame(string winner)
    {
        isGameOver = true;

        winText.text = "Победил: " + winner;
        winText.color = Color.yellow;

        if (!rewardGiven)
        {
            int reward = Random.Range(15, 46);
            int coins = PlayerPrefs.GetInt("Coins", 0) + reward;

            PlayerPrefs.SetInt("Coins", coins);
            PlayerPrefs.Save();

            rewardGiven = true;

            StartCoroutine(ShowRewardAnimation(reward));
        }

        rollButton.interactable = false;
        restartButton.SetActive(true);
        menuButton.SetActive(true);
    }

    IEnumerator ShowRewardAnimation(int reward)
    {
        rewardPanel.SetActive(true);

        float duration = 1f;
        float timer = 0f;
        int displayed = 0;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;

            displayed = Mathf.RoundToInt(Mathf.Lerp(0, reward, t));
            rewardText.text = "+" + displayed;

            yield return null;
        }

        rewardText.text = "+" + reward;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}