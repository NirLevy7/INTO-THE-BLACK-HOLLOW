using UnityEngine;

public class NPCMoveTrigger : MonoBehaviour
{
    [Tooltip("Assign all NPCs you want to trigger here")]
    public EnemyChase[] npcsToMove; // Assign all your NPCs in the Inspector

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        if (other.CompareTag("Player"))
        {
            Debug.Log("[NPCMoveTrigger] Player entered trigger!");
            hasTriggered = true;
            foreach (var npc in npcsToMove)
            {
                if (npc != null)
                {
                    Debug.Log("[NPCMoveTrigger] Triggering " + npc.name);
                    npc.StartNPCMove();
                }
                else
                {
                    Debug.LogWarning("[NPCMoveTrigger] npc reference missing!");
                }
            }
        }
        else
        {
            Debug.Log("[NPCMoveTrigger] Something else entered: " + other.name);
        }
    }
}
