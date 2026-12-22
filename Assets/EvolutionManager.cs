using System.Collections.Generic;
using UnityEngine;

public class EvolutionManager : MonoBehaviour
{
    
    public GameObject stickmanPrefab;
    public Transform spawnPoint;
    public int populationSize = 50;

    private List<StickmanAgent> agents = new List<StickmanAgent>();
    
    private int generation = 1;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnGeneration();
    }

    // Update is called once per frames
    void Update()
    {
        if (AllDead())
        {
            StickmanAgent best = GetBest();
            Debug.Log("Generazione " + generation + ", miglior fitness: " + best.fitness);
            // per ora basta stampare
            enabled = false;
        }
    }

    void SpawnGeneration()
    {
        for (int i = 0; i < populationSize; i++)
        {
            var gameObject = Instantiate(stickmanPrefab, spawnPoint.position, Quaternion.identity);
            agents.Add(gameObject.GetComponent<StickmanAgent>());
        }
    }

    bool AllDead()
    {
        foreach (var agent in agents)
        {
            if (!agent.isDead)
            {
                return false;
            }
        }
        return true;
    }

    StickmanAgent GetBest()
    {
        var best = agents[0];
        foreach (var agent in agents)
        {
            if (agent.fitness > best.fitness)
            {
                best = agent;
            }
        }
        
        return best;
    }
}
