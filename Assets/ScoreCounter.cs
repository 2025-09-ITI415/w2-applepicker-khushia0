using UnityEngine;
using TMPro;  // Needed for TextMeshPro

public class ScoreCounter : MonoBehaviour
{
    [Header("Dynamic")]
    public int score = 0;   // The player’s score

    private TMP_Text uiText;   // Reference to the TMP text component

    void Start()
    {
        // Get the TextMeshPro Text component attached to this GameObject
        uiText = GetComponent<TMP_Text>();

        // Initialize display
        uiText.text = score.ToString("#,0");
    }

    void Update()
    {
        // Keep the TMP text updated with current score
        uiText.text = score.ToString("#,0");
    }
}
