using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public TMP_Text clockText;
    public float gameDuration = 600f;
    float timer;
    int startTime = 19 * 60;
    int endTime = 8 * 60;
    
    void Update()
   {
    timer += Time.deltaTime;
    float progress = Mathf.Clamp01(timer / gameDuration);
    int totalMinutes = (int)Mathf.Lerp(
        startTime,
        endTime + 24 * 60,
        progress
    );
    int hour = (totalMinutes / 60) % 24;
    int minute = totalMinutes % 60;
    string period = hour >= 12 ? "PM" : "AM";
    int displayHour = hour % 12;
    if (displayHour == 0)
        displayHour = 12;
    clockText.text = displayHour.ToString("00") + ":" +
        minute.ToString("00") + " " + period;
    if (progress >= 1f)
    {
        enabled = false;
        clockText.text = "08:00 AM";
        SceneManager.LoadScene("Win");
    }
}
}
