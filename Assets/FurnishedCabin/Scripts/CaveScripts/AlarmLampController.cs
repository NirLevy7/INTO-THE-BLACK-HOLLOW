using UnityEngine;

public class AlarmLampController : MonoBehaviour
{
    public Light[] alarmLights;                    // Assign your Light components here
    public SpriteRenderer[] lampRenderers;         // Assign your SpriteRenderer components here
    public float blinkInterval = 0.5f;             // How quickly the lamps blink
    public Color onColor = Color.red;              // ON color for lamps
    public Color offColor = Color.black;           // OFF color for lamps

    public AudioSource sirenSource;                // Assign your siren AudioSource here

    private bool isFlashing = false;
    private float timer = 0f;
    private bool isLightOn = false;

    void Awake()
    {
        Debug.Log("AlarmLampController: Awake called.");
        SetLamps(false);
        if (sirenSource != null)
        {
            sirenSource.Stop();
            Debug.Log("AlarmLampController: Siren source found and stopped.");
        }
        else
        {
            Debug.LogWarning("AlarmLampController: Siren source is NULL in Awake.");
        }
    }

    // NEW: Call this from WeaponPickup to start alarm after a delay
    public void StartAlarmWithDelay(float delay)
    {
        Debug.Log("AlarmLampController: StartAlarmWithDelay called for delay = " + delay);
        StartCoroutine(AlarmDelayCoroutine(delay));
    }

    private System.Collections.IEnumerator AlarmDelayCoroutine(float delay)
    {
        Debug.Log("AlarmLampController: Coroutine started, waiting for " + delay + " seconds.");
        yield return new WaitForSeconds(delay);
        StartFlashing();
    }

    public void StartFlashing()
    {
        Debug.Log("AlarmLampController: StartFlashing called!");
        isFlashing = true;
        timer = 0f;
        SetLamps(true);

        if (sirenSource != null && !sirenSource.isPlaying)
        {
            Debug.Log("AlarmLampController: Playing siren.");
            sirenSource.Play();
        }
        else if (sirenSource == null)
        {
            Debug.LogWarning("AlarmLampController: sirenSource is NULL!");
        }
    }

    void Update()
    {
        if (!isFlashing) return;

        timer += Time.deltaTime;
        if (timer >= blinkInterval)
        {
            timer = 0f;
            isLightOn = !isLightOn;
            Debug.Log("AlarmLampController: Blinking lamps. State: " + isLightOn);
            SetLamps(isLightOn);
        }
    }

    void SetLamps(bool state)
    {
        Debug.Log("AlarmLampController: SetLamps called, state = " + state);
        foreach (var light in alarmLights)
        {
            if (light != null)
            {
                light.enabled = state;
                Debug.Log("AlarmLampController: Set Light " + light.gameObject.name + " to " + state);
            }
            else
            {
                Debug.LogWarning("AlarmLampController: Found NULL in alarmLights!");
            }
        }

        foreach (var sr in lampRenderers)
        {
            if (sr != null)
            {
                sr.color = state ? onColor : offColor;
                Debug.Log("AlarmLampController: Set SpriteRenderer " + sr.gameObject.name + " to color " + (state ? onColor : offColor));
            }
            else
            {
                Debug.LogWarning("AlarmLampController: Found NULL in lampRenderers!");
            }
        }
    }

    // OPTIONAL: Call this method if you want to stop the alarm and siren later
    public void StopAlarm()
    {
        Debug.Log("AlarmLampController: StopAlarm called!");
        isFlashing = false;
        SetLamps(false);
        if (sirenSource != null && sirenSource.isPlaying)
        {
            sirenSource.Stop();
            Debug.Log("AlarmLampController: Siren stopped.");
        }
    }
}
