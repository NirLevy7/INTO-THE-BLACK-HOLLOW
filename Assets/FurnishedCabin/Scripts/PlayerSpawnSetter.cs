using UnityEngine;

public class PlayerSpawnSetter : MonoBehaviour
{
    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        GameObject spawn = GameObject.Find("PlayerSpawn");
        if (player != null && spawn != null)
        {
            player.transform.position = spawn.transform.position;
            player.transform.rotation = spawn.transform.rotation; // Optional: matches rotation
        }
    }
}
