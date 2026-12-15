
using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("MainMenuのボタン")]
    public Button[] menuButtons;

    [Header("各画面のPanel")]
    public GameObject[] menuPanels;

    void Start()
    {
        // ボタンに処理を登録
        for (int i = 0; i < menuButtons.Length; i++)
        {
            int index = i + 1;

            menuButtons[i].onClick.AddListener(
                () => ShowMenu(index)
            );
        }

        // 最初はMainMenuを表示
        ShowMenu(0);
    }

    // 画面を切り替える
    public void ShowMenu(int index)
    {
        // すべての画面を非表示にする
        foreach (GameObject panel in menuPanels)
        {
            panel.SetActive(false);
        }

        // 選択した画面だけ表示する
        menuPanels[index].SetActive(true);
    }

    // MainMenuに戻る
    public void ReturnToMainMenu()
    {
        ShowMenu(0);
    }
}
