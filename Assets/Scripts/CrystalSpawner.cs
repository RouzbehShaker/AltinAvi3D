using UnityEngine;

public class CrystalSpawner : MonoBehaviour
{
    public GameObject crystalPrefab;
    public Transform[] spawnPoints;
    public GameManager manager;
    public int maxCrystals = 3;

    private int currentCrystals = 0;

    void Start()
    {
        for (int i = 0; i < maxCrystals; i++)
        {
            SpawnCrystal();
        }
    }

    public void SpawnCrystal()
    {
        if (crystalPrefab == null || spawnPoints.Length == 0)
        {
            return;
        }

        if (manager != null && manager.isGameOver)
        {
            return;
        }

        int randomIndex = Random.Range(0, spawnPoints.Length);
        GameObject obj = Instantiate(crystalPrefab, spawnPoints[randomIndex].position, Quaternion.identity);
        CrystalItem item = obj.GetComponent<CrystalItem>();

        if (item != null)
        {
            item.manager = manager;
            item.spawner = this;
        }

        currentCrystals++;
    }

    public void OnCrystalCollected()
    {
        currentCrystals--;
        if (currentCrystals < maxCrystals)
        {
            SpawnCrystal();
        }
    }
}