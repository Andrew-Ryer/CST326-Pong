using System.Collections;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [Header("references")]
    public TextMeshProUGUI leftScoreText;
    public TextMeshProUGUI rightScoreText;

    [Header("effects")]
    public float punchScale = 1.25f;
    public float punchTime = 0.15f;

    int leftScore = 0;
    int rightScore = 0;

    public void AddLeftScore()
    {
        leftScore += 1;
        UpdateUI();
        // Popping like animation
        StartCoroutine(Punch(leftScoreText));
    }

    public void AddRightScore()
    {
        rightScore += 1;
        UpdateUI();
        // Popping like animation
        StartCoroutine(Punch(rightScoreText));
    }

    void UpdateUI()
    {
        leftScoreText.text = $"Left: {leftScore}";
        rightScoreText.text = $"Right: {rightScore}";
    }

    IEnumerator Punch(TextMeshProUGUI text)
    {
        Transform t = text.transform;
        Vector3 originalScale = t.localScale;

        t.localScale = originalScale * punchScale;
        yield return new WaitForSeconds(punchTime);

        t.localScale = originalScale;
    }
}