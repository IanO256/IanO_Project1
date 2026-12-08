using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ClosingManager : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI myText;
    [SerializeField] public GameObject dialogBox;
    [SerializeField] public GameObject button;

    private bool isResetting = false;

    void Start()
    {
        UIPlayerInteraction.moralityChange += changeMorality;
    }


    void OnDestroy()
    {
        UIPlayerInteraction.moralityChange -= changeMorality;
    }

    public void ResetCurrentScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void changeMorality(float newMorality)
    {

        if (isResetting) return;

        if (newMorality >= 5f)
        {
            dialogBox.SetActive(true);
            myText.text = "CONGRATULATIONS HERO!" + "  Press K to end the game.";
            StartCoroutine(ResetAfterDelay(5f));
        }
        else if (newMorality <= -5f)
        {
            dialogBox.SetActive(true);
            myText.text = "WELCOME VILLAIN!" + "  Press K to end the game.";
            StartCoroutine(ResetAfterDelay(5f));
        }
    }

    private IEnumerator ResetAfterDelay(float delay)
    {
        isResetting = true;
        yield return new WaitForSeconds(delay);
        ResetCurrentScene();
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            QuitGame();
        }
    }
}

