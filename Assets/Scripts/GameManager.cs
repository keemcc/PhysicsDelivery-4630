using UnityEngine; 
 using TMPro; 
  
public class GameManager : SingletonBehaviour<GameManager> 
 { 
     public int targetScore = 3; 
     public int startingAttempts = 3; 
  
    public TMP_Text deliveriesText; 
     public TMP_Text attemptsText; 
     public TMP_Text statusText;
    public GameObject GameOverGroup;
  
    private int currentScore = 0; 
     private int currentAttempts; 
  
    public bool isPlaying = true; 
  
    void Start() 
     { 
         currentAttempts = startingAttempts; 
  
        UpdateUI(); 
  
        if (statusText != null)
        statusText.text = ""; 
     } 
  
    public void AddScore() 
     { 
         if (!isPlaying) 
             return; 
  
        currentScore++; 
  
        UpdateUI(); 
  
        if (currentScore >= targetScore) 
         { 
             WinGame(); 
         } 
     } 
  
    public void LoseAttempt() 
     { 
         if (!isPlaying) 
             return; 
  
        currentAttempts--; 
  
        UpdateUI(); 
  
        if (currentAttempts <= 0) 
         { 
             LoseGame(); 
         } 
     } 
  
    void UpdateUI() 
     { 
        if (deliveriesText != null)
         deliveriesText.text = 
             "Deliveries: " + 
             currentScore + 
             " / " + 
             targetScore;

        if (attemptsText != null)
            attemptsText.text = 
             "Attempts: " + 
             currentAttempts; 
     } 
  
    void WinGame() 
     { 
         isPlaying = false;

        if (statusText != null)
            statusText.text = 
             "YOU WIN!";

        if (GameOverGroup != null) GameOverGroup.SetActive(true);
     } 
  
    void LoseGame() 
     { 
         isPlaying = false;

        if (statusText != null)
            statusText.text = 
             "GAME OVER";

        if (GameOverGroup != null) GameOverGroup.SetActive(true);
    } 
 } 
