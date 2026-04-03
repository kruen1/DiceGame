using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class CharacterSetup : MonoBehaviour
{
    public TMP_InputField leftNameInput;
    public TMP_InputField rightNameInput;

    public void StartGame()
    {
        string leftName = leftNameInput.text;
        string rightName = rightNameInput.text;

        if (leftName == "")
            leftName = "Player 1";

        if (rightName == "")
            rightName = "Player 2";

        PlayerPrefs.SetString("LeftName", leftName);
        PlayerPrefs.SetString("RightName", rightName);

        SceneManager.LoadScene("GameScene");
    }
}