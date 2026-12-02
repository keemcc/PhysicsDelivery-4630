using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class TimerUI : MonoBehaviour
{
    TextMeshProUGUI m_TextMeshProUGUI;
    float cacheTime = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_TextMeshProUGUI = GetComponent<TextMeshProUGUI>();
        cacheTime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance.isPlaying)
        m_TextMeshProUGUI.text = "Time: " + (int)(Time.time - cacheTime) + "s";
    }
}
