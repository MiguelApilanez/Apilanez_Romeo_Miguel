using System.Collections.Generic;
using UnityEngine;

public class SteadyTurret : MonoBehaviour
{
    Queue<GameObject> projectilPool;

    [SerializeField]
    GameObject projectilPrefab;
    [SerializeField]
    int projectilesAmount;
    [SerializeField]
    float projectilPeriod;
    [SerializeField]
    Transform projectileSpawnPoint;

    float currentPeriod;
    private void Awake()
    {
        currentPeriod = 0;
        projectilPool = new Queue<GameObject>();

        for(int i = 0; i < projectilesAmount; i++)
        {
            GameObject projectile = Instantiate(projectilPrefab, projectileSpawnPoint.position, projectileSpawnPoint.rotation);
            projectile.SetActive(false);
            projectilPool.Enqueue(projectile);
        }
    }


    // Update is called once per frame
    void Update()
    {
        currentPeriod += Time.deltaTime;
        if(currentPeriod >= projectilPeriod)
        {
            GameObject projectile = projectilPool.Dequeue();
            projectile.SetActive(true);            
            projectilPool.Enqueue(projectile);
            currentPeriod = 0;
        }


    }
}
