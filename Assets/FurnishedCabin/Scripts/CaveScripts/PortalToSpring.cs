using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PortalToSpring : MonoBehaviour
{
    public string springSceneName = "Spring";
    public AudioSource audioSource;             // Portal's AudioSource for warning
    public AudioClip warningClip;               // Assign your warning voice line
    public AudioSource alarmAudioSource;        // Assign your alarm AudioSource here
    public float alarmDuckVolume = 0.1f;        // Volume during warning (0 = silent)
    public float alarmNormalVolume = 1.0f;      // Normal alarm volume
    public float alarmFadeDuration = 0.3f;      // How quickly to fade in/out (seconds)

    private bool isFading = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bool bossDead = GameManager.Instance != null && GameManager.Instance.bossIsDead;
            bool allCoins = GameManager.Instance != null && GameManager.Instance.allCoinsCollected;

            if (bossDead && allCoins)
            {
                if (GameManager.Instance != null)
                    GameManager.Instance.cameFromCave = true;
                SceneManager.LoadScene(springSceneName);
            }
            else
            {
                if (audioSource != null && warningClip != null && !audioSource.isPlaying)
                {
                    StartCoroutine(PlayWarningAndDuckAlarmSmooth());
                }
            }
        }
    }

    private IEnumerator PlayWarningAndDuckAlarmSmooth()
    {
        if (alarmAudioSource != null)
            yield return StartCoroutine(FadeAlarmVolume(alarmAudioSource, alarmAudioSource.volume, alarmDuckVolume, alarmFadeDuration));

        audioSource.PlayOneShot(warningClip);

        yield return new WaitForSeconds(warningClip.length);

        if (alarmAudioSource != null)
            yield return StartCoroutine(FadeAlarmVolume(alarmAudioSource, alarmAudioSource.volume, alarmNormalVolume, alarmFadeDuration));
    }

    private IEnumerator FadeAlarmVolume(AudioSource source, float from, float to, float duration)
    {
        isFading = true;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            source.volume = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }
        source.volume = to;
        isFading = false;
    }
}
