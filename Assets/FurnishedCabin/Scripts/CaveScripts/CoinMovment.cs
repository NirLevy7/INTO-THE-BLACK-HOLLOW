using UnityEngine;

public class CoinFancyMotion : MonoBehaviour
{
    public float circleRadius = 0.1f;    // Circle orbit size
    public float circleSpeed = 2.0f;     // How fast it orbits
    public float bobHeight = 0.1f;       // Max vertical bob distance
    public float bobSpeed = 2.5f;        // How fast it bobs up/down
    private Vector3 startPos;
    private float angle;

    void Start()
    {
        startPos = transform.position;
        angle = Random.Range(0f, 2 * Mathf.PI); // randomize phase
    }

    void Update()
    {
        angle += circleSpeed * Time.deltaTime;
        float x = Mathf.Cos(angle) * circleRadius;
        float z = Mathf.Sin(angle) * circleRadius;
        float y = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = startPos + new Vector3(x, y, z);
    }
}
