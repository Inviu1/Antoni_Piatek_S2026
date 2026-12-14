using UnityEngine;

public class KeySpawner : MonoBehaviour
{
    private SlimeHealth[] slimes;

    void Start()
    {
        // Find all active slimes in the scene.
        slimes = FindObjectsByType<SlimeHealth>(FindObjectsSortMode.None);

        // Make sure at least one slime exists.
        if (slimes.Length == 0)
        {
            Debug.LogError("KeySpawner: No slimes found in the scene");
            return;
        }

        // Select one random slime.
        int randomIndex = Random.Range(0, slimes.Length);

        SlimeHealth selectedSlime = slimes[randomIndex];

        // Check that the selected slime has a key visual.
        if (selectedSlime.keyVisual == null)
        {
            Debug.LogError("KeySpawner: The selected slime has no KeyVisual assigned!");
            return;
        }

        selectedSlime.dropsKey = true;
        selectedSlime.keyVisual.SetActive(true);

        Debug.Log("Key carrier selected: " + selectedSlime.name);
        Debug.Log("Key activeSelf: " + selectedSlime.keyVisual.activeSelf);
        Debug.Log("Key activeInHierarchy: " + selectedSlime.keyVisual.activeInHierarchy);
    }
}