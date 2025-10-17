using UnityEngine;

public class WinWindow : MonoBehaviour
{
    [SerializeField] private GameObject winPanel;

    void Start()
    {
        CloseWinWindow();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ghost"))
        {
            other.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            ShowWinWindow();
        }

        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>().StartGhost();
        }
    }

    void ShowWinWindow()
    {
        winPanel.SetActive(true);
    }

    void CloseWinWindow()
    {
        winPanel.SetActive(false);
    }
    
    public void QuitGame()
    {
        Application.Quit();
    }
}
