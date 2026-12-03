
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenuManager : MonoBehaviour
{
    [Header("左側のボタン")]
    public Button[] categoryButtons;

    [Header("右側のパネル")]
    public GameObject[] categoryPanels;

    void Start()
    {
        // 最初はすべてのパネルを非表示にする
        foreach (GameObject panel in categoryPanels)
        {
            panel.SetActive(false);
        }

        // 各ボタンに処理を登録する
        for (int i = 0; i < categoryButtons.Length; i++)
        {
            int index = i;

            categoryButtons[i].onClick.AddListener(
                () => ShowPanel(index)
            );
        }
    }

    // パネルを切り替える
    public void ShowPanel(int index)
    {
        // すべてのパネルを非表示にする
        foreach (GameObject panel in categoryPanels)
        {
            panel.SetActive(false);
        }

        // 選択したパネルだけ表示する
        categoryPanels[index].SetActive(true);
    }
}
