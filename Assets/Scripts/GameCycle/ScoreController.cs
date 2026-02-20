using TMPro;
using UnityEngine;

public class ScoreController : MonoBehaviour, IScoreController
{
    public int Score => _score;

    [SerializeField] private TextMeshProUGUI _scoreText;

    private int _score;

    public void ResetScore()
    {
        _score = 0;
        UpdateUI();
    }

    public void AddScore(int value)
    {
        _score += value;
        UpdateUI();
    }

    private void UpdateUI()
    {
        _scoreText.text = _score.ToString();
    }
}
