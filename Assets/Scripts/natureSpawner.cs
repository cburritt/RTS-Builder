using System.Collections.Generic;
using UnityEngine;

public class natureSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public List<GameObject> prefabsToSpawn; // Prefabs you want to spawn
    public int spawnCount = 10; // How many objects to spawn

    [Header("Target Plane")]
    public GameObject targetPlane; // The plane where objects will spawn

    void Start()
    {
        if (targetPlane == null || prefabsToSpawn.Count == 0)
        {
            Debug.LogError("Please assign a target plane and at least one prefab.");
            return;
        }

        SpawnObjects();
    }

    void SpawnObjects()
    {
        // Get plane bounds from its collider
        Collider planeCollider = targetPlane.GetComponent<Collider>();

        if (planeCollider == null)
        {
            Debug.LogError("Target plane needs a Collider to determine bounds.");
            return;
        }

        for (int i = 0; i < spawnCount; i++)
        {
            // Random position inside collider bounds
            Vector3 randomPosition = new Vector3(
                Random.Range(planeCollider.bounds.min.x, planeCollider.bounds.max.x),
                planeCollider.bounds.max.y, // spawn on top of plane
                Random.Range(planeCollider.bounds.min.z, planeCollider.bounds.max.z)
            );

            // Pick random prefab
            GameObject prefab = prefabsToSpawn[Random.Range(0, prefabsToSpawn.Count)];

            // Instantiate object
            GameObject newObj = Instantiate(prefab, randomPosition, Quaternion.identity);
            newObj.transform.SetParent(targetPlane.transform, true);
        }
    }
}
