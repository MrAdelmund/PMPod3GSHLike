using UnityEngine;

public class KillCounterUI : MonoBehaviour
{
    [SerializeField] private TMPro.TextMeshProUGUI killText;
    void Start()
    {
      ScoreManager1.Instance.OnKillCountChanged += UpdateKills;
        UpdateKills();
    }

    // Update is called once per frame
    void UpdateKills()
    {
        killText.text = ScoreManager1.Instance.killCount.ToString();
    }
}
