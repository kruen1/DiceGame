using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    void Awake()
    {
        if (!PlayerPrefs.HasKey("Initialized"))
        {
            PlayerPrefs.DeleteAll();

            PlayerPrefs.SetInt("Coins", 0);
            PlayerPrefs.SetInt("OwnedDice_white", 1);
            PlayerPrefs.SetString("SelectedDice", "white");

            PlayerPrefs.SetFloat("MusicVolume", 1f);
            PlayerPrefs.SetFloat("SFXVolume", 1f);
            PlayerPrefs.SetFloat("MouseSensitivity", 1f);

            PlayerPrefs.SetInt("Initialized", 1);
            PlayerPrefs.Save();
        }
    }
}