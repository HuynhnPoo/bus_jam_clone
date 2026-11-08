using UnityEngine;
using TMPro; // Nếu dùng TextMeshPro
using UnityEngine.UI; // Nếu dùng Text UI truyền thống

public class AutoNumberUIText : MonoBehaviour
{
    [ContextMenu("Update Numbers")]
    public void UpdateChildNumbers()
    {
        int childCount = transform.childCount;
      //  Button[] allButtons = GetComponentsInChildren<Button>();
        //Debug.Log("Tìm thấy tổng số button: " + allButtons.Length);
        for (int i = 0; i < childCount; i++)
        {
            Transform child = transform.GetChild(i);
            int numberToShow = i + 1; // Đánh số từ 1 đến childCount

            // 1. Thử tìm và cập nhật TextMeshPro (TMP)
            TextMeshProUGUI tmpText = child.GetComponentInChildren<TextMeshProUGUI>();
            if (tmpText != null)
            {
                tmpText.text = numberToShow.ToString();
              //  continue;
            }

            // 2. Nếu không có TMP, tìm UI Text thường
            Text legacyText = child.GetComponentInChildren<Text>();
            if (legacyText != null)
            {
                legacyText.text = numberToShow.ToString();
            }


            //Debug.Log(button);
            //  if (button == null) return;
            Button button = child.GetComponentInChildren<Button>();
            if (button != null)
            {
                button.onClick.RemoveAllListeners();

                int level = numberToShow; // Tạo biến cục bộ tránh lỗi closure
                button.onClick.AddListener(() =>
                {
                    OnLevelClicked(level);
                });
            }
        }
    }

     void OnLevelClicked(int currentLevel)
    {
        Debug.Log("sô level được click là "+ currentLevel);
        GameManager.Instance.LevelIndex = currentLevel;
        UIManager.Instance.ChangeScene(UIManager.SceneType.GamePlay);
    }

    //private void Awake()
    //{
    //    // Tự động chạy khi game bắt đầu
    //    UpdateChildNumbers();
    //}
    private void Awake ()
    {
        // Tự động chạy khi game bắt đầu
        UpdateChildNumbers();
    }
}