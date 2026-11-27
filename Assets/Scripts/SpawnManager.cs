using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    //This script allows me to spawn and tweak spawn settings for game objects added to the spawn list

    //Below are the spawn settings used for each spawnable objects
    [System.Serializable]
    public class SpawnSettings
    {
        public string spawnName;
        public GameObject prefab;

        [Min(0.1f)]
        public float minSpawnDistance = 5f;

        [Min(0.1f)]
        public float maxSpawnDistance = 10f;

        public float spawnAheadDistance = 15f;

        [Range(0f, 1f)]
        public float spawnChance = 1f;

        public float minY = -7f;
        public float maxY = -5f;

        [System.NonSerialized]
        public float nextSpawnX;
    }

    public Transform player;
    public SpawnSettings[] spawningObjects;

    void Start()
    {
        foreach (SpawnSettings spawn in spawningObjects)
        {
            spawn.nextSpawnX = player.position.x + spawn.spawnAheadDistance;
        }
    }

    void Update()
    {
        if (player)
        {
            foreach (SpawnSettings spawn in spawningObjects)
            {
                if (spawn.prefab == null)
                {
                    continue;
                }

                while (player.position.x + spawn.spawnAheadDistance >= spawn.nextSpawnX)
                {
                    if (Random.value < spawn.spawnChance)
                    {
                        spawnObject(spawn);
                    }

                    resetSpawnDistance(spawn);
                }
            }
        }
    }




    void spawnObject(SpawnSettings spawn)
    {
        Vector3 spawnPosition = new Vector3(spawn.nextSpawnX,Random.Range(spawn.minY, spawn.maxY),transform.position.z);

        Instantiate(spawn.prefab,spawnPosition,Quaternion.identity);
    }

    void resetSpawnDistance(SpawnSettings spawn)
    {
        spawn.nextSpawnX += Mathf.Max(0.1f,Random.Range(spawn.minSpawnDistance, spawn.maxSpawnDistance));
    }
}