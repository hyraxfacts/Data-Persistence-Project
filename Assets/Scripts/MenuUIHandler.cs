using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuUIHandler : MonoBehaviour
{
    public GameObject playerInputText;
    public string playerName;

    public void Update()
    {
        GetPlayerName();
    }

    public void GetPlayerName()
    {
        string playerName = playerInputText.GetComponent<TMP_InputField>().text;

        ScoreHandler.Instance.PlayerNameEntered(playerName);
    }
    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
