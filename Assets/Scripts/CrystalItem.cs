using UnityEngine;

public class CrystalItem : MonoBehaviour
{
    public int scoreValue = 10;
    public float rotateSpeed = 90f;
    public ParticleSystem collectEffect;
    public GameManager manager;
    public CrystalSpawner spawner;

    void Start()
    {
        if (manager == null)
        {
            manager = FindFirstObjectByType<GameManager>();
        }
    }

    void Update()
    {
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (manager != null)
            {
                manager.AddScore(scoreValue);
            }

            if (collectEffect != null)
            {
                ParticleSystem fx = Instantiate(collectEffect, transform.position, Quaternion.identity);
                fx.Play();
                Destroy(fx.gameObject, 2f);
            }

            if (spawner != null)
            {
                spawner.OnCrystalCollected();
            }

            Destroy(gameObject);
        }
    }
}