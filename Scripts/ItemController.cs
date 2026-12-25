using UnityEngine;

// A sealing stone. Lights up the first time the player touches it.
public class ItemController : MonoBehaviour
{
    public GameObject particles;
    public GameObject pointLight;

    public GameController GameManager;

    private bool activated = false;

    private void Start()
    {
        particles.SetActive(false);
        pointLight.SetActive(false);

        GameManager = GameObject.Find("GameManager").GetComponent<GameController>();
        if (GameManager == null)
        {
            Debug.LogError("The GameManager object needs a GameController script.");
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Each stone only counts once.
        if (collision.gameObject.name == "Player" && !activated)
        {
            if (particles != null)
            {
                particles.SetActive(true);
            }

            if (pointLight != null)
            {
                pointLight.SetActive(true);
            }

            activated = true;

            // Go through the property so the UI and win check update too.
            GameManager.SealStones += 1;
        }
    }
}
