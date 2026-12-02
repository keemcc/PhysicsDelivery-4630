using System.Collections;
using UnityEngine;

public class SlowMoPowerup : MonoBehaviour
{
    [Header("Slow-Mo Settings")]
    [Tooltip("0.2 means the game runs at 20% speed")]
    public float slowDownFactor = 0.2f;
    public float duration = 3f;

    [Header("References")]
    public GameObject visualModel; // Assign the mesh/sprite child here so we can hide it on pickup

    private Collider col;
    private bool isCollected = false;

    void Start()
    {
        col = GetComponent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Make sure your Player GameObject has the "Player" tag
        if (!isCollected && other.CompareTag("Player"))
        {
            isCollected = true;
            StartCoroutine(ActivateSlowMotion());
        }
    }

    private IEnumerator ActivateSlowMotion()
    {
        // 1. Hide the powerup and disable its collider while the effect is active
        if (visualModel != null) visualModel.SetActive(false);
        if (col != null) col.enabled = false;

        // 2. Slow down time and adjust fixedDeltaTime so physics stay smooth
        Time.timeScale = slowDownFactor;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;

        // 3. Wait using Realtime so the duration isn't affected by slow-mo
        yield return new WaitForSecondsRealtime(duration);

        // 4. Reset time back to normal
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;

        // 5. Destroy the powerup object
        Destroy(gameObject);
    }

    // Safety net: resets time if the powerup is destroyed mid-effect (e.g., scene reload)
    private void OnDestroy()
    {
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
    }
}

