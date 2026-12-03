
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class EndingInfo
{
    [Header("パネル")]
    public GameObject panel;

    [Header("表示内容")]
    public TMP_Text endingTitle;
    public Image endingImage;
    public TMP_Text endingSummary;

    [Header("エンディング情報")]
    public string endingName;

    public Sprite endingSprite;

    [TextArea(3, 6)]
    public string summary;

    [Header("回収状況")]
    public bool isCollected;
}

public class EndingMenuManager : MonoBehaviour
{
    [Header("左側のボタン")]
    public Button[] endingButtons;

    [Header("エンディング情報")]
    public EndingInfo[] endings;

    void Start()
    {
        // 最初はすべてのパネルを非表示にする
        foreach (EndingInfo ending in endings)
        {
            ending.panel.SetActive(false);
        }

        // ボタンに処理を登録
        for (int i = 0; i < endingButtons.Length; i++)
        {
            int index = i;

            endingButtons[i].onClick.AddListener(
                () => ShowEnding(index)
            );
        }
    }

    public void ShowEnding(int index)
    {
        // すべてのパネルを非表示にする
        foreach (EndingInfo ending in endings)
        {
            ending.panel.SetActive(false);
        }

        // 選択したパネルを表示する
        EndingInfo info = endings[index];
        info.panel.SetActive(true);

        // 回収状況によって表示を変更
        if (info.isCollected)
        {
            info.endingTitle.text = info.endingName;
            info.endingImage.sprite = info.endingSprite;
            info.endingImage.color = Color.white;
            info.endingSummary.text = info.summary;
        }
        else
        {
            info.endingTitle.text = "???";
            info.endingImage.color = Color.black;
            info.endingSummary.text = "???";
        }
    }
}
