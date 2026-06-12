using UnityEngine;

public class MutantRevealer : MonoBehaviour
{
    public GameObject[] mutants; // Assign mutant GameObjects in Inspector

    void Start()
    {
        Debug.Log("[MutantRevealer] Running in Spring Scene. cameFromCave: " +
            (GameManager.Instance != null ? GameManager.Instance.cameFromCave.ToString() : "null GameManager"));

        if (GameManager.Instance != null && GameManager.Instance.cameFromCave)
        {
            foreach (GameObject mutant in mutants)
            {
                // Reveal all renderers
                foreach (var renderer in mutant.GetComponentsInChildren<Renderer>())
                {
                    renderer.enabled = true;
                }

                // Start movement if EnemyChase is present
                var enemyChase = mutant.GetComponent<EnemyChase>();
                if (enemyChase != null)
                {
                    Debug.Log("[MutantRevealer] Starting move for " + mutant.name);
                    enemyChase.StartNPCMove();
                }
                else
                {
                    Debug.LogWarning("[MutantRevealer] EnemyChase not found on " + mutant.name);
                }
            }
        }
        else
        {
            Debug.Log("[MutantRevealer] Mutants remain hidden.");
        }
    }
}
