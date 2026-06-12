using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class ScaryStorageEntrance : MonoBehaviour
{
    public Light hallwayLight;
    public DoubleSlidingDoor door;
    public float darknessDuration = 3f;
    public float flashIntensity = 200f;
    public float flashDuration = 3.5f;
    public GameObject pictureToHide;

    private bool hasPlayed = false;

    void Start()
    {
        if (hasPlayed)
        {
            gameObject.SetActive(false);
            return;
        }

        RenderSettings.ambientLight = new Color(0.01f, 0.01f, 0.01f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = Color.black;
        RenderSettings.fogDensity = 0.04f;

        if (hallwayLight != null)
            hallwayLight.enabled = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasPlayed)
        {
            if (pictureToHide != null)
                pictureToHide.SetActive(false);

            StartCoroutine(ScareSequence());
        }
    }

    private IEnumerator ScareSequence()
    {
        hasPlayed = true;
        GetComponent<Collider>().enabled = false;

        hallwayLight.enabled = false;
        door.OpenDoors();
        yield return new WaitForSeconds(darknessDuration);
        door.CloseDoors();

        StorageDoorTrigger doorTrigger = FindObjectOfType<StorageDoorTrigger>();
        if (doorTrigger != null)
            doorTrigger.DisableTrigger();

        yield return new WaitForSeconds(1.5f);
        yield return StartCoroutine(FlashLightEffect());

        SceneManager.LoadScene("CaveScene");
    }

    private IEnumerator FlashLightEffect()
    {
        float originalIntensity = hallwayLight.intensity;
        hallwayLight.intensity = flashIntensity;
        hallwayLight.enabled = true;

        yield return new WaitForSeconds(flashDuration);

        hallwayLight.enabled = false;
    }
}
