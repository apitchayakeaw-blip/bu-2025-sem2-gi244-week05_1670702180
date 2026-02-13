using UnityEngine;

public class WaveController : MonoBehaviour
{

    public Transform[] spawenPoint;
    
    public Wave wave;
    private int spawenEnemies = 0;
    private float nextSpawnedTime = 0;

    
    public void ChangeWave(Wave wave)
    {
        this.wave = wave;
        spawenEnemies = 0;
        nextSpawnedTime = Time.time;
    }
    
    public bool IsCompleted()
    {
        return spawenEnemies >= wave.enemyCount;
    }

    
    void Update()
    {
        
        float t = Time.time;
        
        if (spawenEnemies < wave.enemyCount && t > nextSpawnedTime)
        {
             Spaw();
             spawenEnemies++;
             nextSpawnedTime = t + wave.spawnInterval;
        }
        
    }

    void Spaw()
    {
        int enemtIndex = Random.Range(0,wave.enemyPrefabs.Length);
        int pointIndex = Random.Range(0,spawenPoint.Length);

        var prefab = wave.enemyPrefabs[enemtIndex];
        var point = spawenPoint[pointIndex];

        Instantiate(prefab, point.position, Quaternion.Euler(0,180,0));
    }
}
