using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnRate = 2f;
    public float heightRange = 2f;
    public float gapSize = 3f;
    private float timer = 0f;
    
    void Update()
    {
        timer += Time.deltaTime;
        if(timer >= spawnRate)
        {
            SpawnPipe();
            timer = 0f;
        }
       
    }
    void SpawnPipe()
    {
        float randomY = Random.Range(-heightRange, heightRange);
        Vector3 topPos = new Vector3
        (
            transform.position.x,
            randomY + gapSize,
            0f
        );
        GameObject top = Instantiate(pipePrefab, topPos, Quaternion.identity);
        top.transform.localScale = new Vector3(1f, 3f, 1f);
        
        Vector3 botPos = new Vector3(
            transform.position.x,
            randomY - gapSize,
            0f
        );
        GameObject bot = Instantiate(pipePrefab, botPos, Quaternion.identity);
        bot.transform.localScale = new Vector3(1f, 3f, 1f);
       // Instantiate(pipePrefab, spawnPos, Quaternion.identity);
    }
}
  
    

