using UnityEngine;
using System;
using System.Collections.Generic;

public class BoidManager : MonoBehaviour
{
    [Range(0f, 1000f)]
    [SerializeField] private int numberOfBoids;
    private int currentNumberOfBoids; 

    public GameObject boidPrefab; 
    public List<GameObject> boidList = new List<GameObject>();
    public List<Boid> boids = new List<Boid>();

    [SerializeField] private int spawnRadius = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {        

        currentNumberOfBoids = numberOfBoids; 
        generateBoids();

    }

    // Update is called once per frame
    void Update()
    {
        if (currentNumberOfBoids != numberOfBoids) 
        {
            clearBoidList();
            generateBoids();
            currentNumberOfBoids = numberOfBoids; 
        }


    }

    public void generateBoids() 
    {
        Vector2 randomPos = new Vector2(UnityEngine.Random.Range(-14 + spawnRadius, 14 - spawnRadius), UnityEngine.Random.Range(-8 + spawnRadius, 8 - spawnRadius));
        float randomRotation = UnityEngine.Random.Range(0f, 360f);


        for (int i = 0; i < numberOfBoids; i++) 
        {
            GameObject nBoid = Instantiate(boidPrefab, randomPos, Quaternion.Euler(0f, 0f, randomRotation)); 
            boidList.Add(nBoid);
            boids.Add(nBoid.GetComponent<Boid>());
            randomPos = new Vector2(UnityEngine.Random.Range(-14 + spawnRadius, 14 - spawnRadius), UnityEngine.Random.Range(-8 + spawnRadius, 8 - spawnRadius)); //UnityEngine.Random.insideUnitCircle * spawnRadius;
            randomRotation = UnityEngine.Random.Range(0f, 360f);
        } 
    }

    public void clearBoidList() 
    {
        for(int i = boidList.Count - 1; i >= 0; i--) 
        {
            Destroy(boidList[i]);
        }

        for(int i = boids.Count - 1; i >= 0; i--) 
        {
            Destroy(boids[i]);
        }

        boidList.Clear();
        boids.Clear();
    }
}
