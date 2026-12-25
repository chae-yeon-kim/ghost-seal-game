using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Tracks activated stones and player HP, updates the UI, and ends the game.
public class GameController : MonoBehaviour
{
    private int _maxStones = 4;
    public int _StonesActivated = 0;
    private int _playerHP = 1;

    public TMP_Text ActivatedText;
    public TMP_Text ProgressText;

    public Button WinButton;
    public Button LoseButton;

    private void Start()
    {
        _StonesActivated = 0;
        _playerHP = 1;
        _maxStones = 4;

        ActivatedText.text += _StonesActivated;
    }

    public int SealStones
    {
        get { return _StonesActivated; }
        set
        {
            _StonesActivated = value;
            ActivatedText.text = "Stones Activated: " + _StonesActivated;

            if (_StonesActivated >= _maxStones)
            {
                WinButton.gameObject.SetActive(true);
                Time.timeScale = 0f; // pause the game
            }
            else
            {
                ProgressText.text = $"Remaining seal stones: {_maxStones - _StonesActivated}";
            }
        }
    }

    public int HP
    {
        get { return _playerHP; }
        set
        {
            _playerHP = value;

            if (_playerHP <= 0)
            {
                LoseButton.gameObject.SetActive(true);
                Time.timeScale = 0f; // pause the game
            }
        }
    }

    // Called by the win and lose buttons.
    public void RestartScene()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1f;
    }
}
