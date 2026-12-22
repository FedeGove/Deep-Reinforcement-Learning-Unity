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
        SpawnGeneration(null); 
    }

    // Update is called once per frames
    void Update()
    {
        if (AllDead())
        {
            agents.Sort((a, b) => b.fitness.CompareTo(a.fitness));   // dal migliore al peggiore
            StickmanAgent best = agents[0];
            Debug.Log("Gen " + generation + ": fitness " + best.fitness + ", passi " + best.steps + ", morte: " + best.deathCause);

            List<NeuralNetwork> parents = new List<NeuralNetwork>();
            for (int i = 0; i < 10; i++) parents.Add(agents[i].brain.Clone());

            foreach (var agent in agents) Destroy(agent.gameObject);
            agents.Clear();
            generation++;
            SpawnGeneration(parents);
        }
    }

    void SpawnGeneration(List<NeuralNetwork> parents)
    {
        for (int i = 0; i < populationSize; i++)
        {
            var clone = Instantiate(stickmanPrefab, spawnPoint.position, Quaternion.identity);
            var agent = clone.GetComponent<StickmanAgent>();
            agents.Add(agent);

            if (parents != null)
            {
                if (i == 0)
                {
                    agent.brain = parents[0].Clone();   // il campione, intatto
                }
                else
                {
                    agent.brain = parents[Random.Range(0, parents.Count)].Clone();
                    agent.brain.Mutate(0.1f, Random.Range(0.05f, 0.5f));
                }
            }

            foreach (var sr in clone.GetComponentsInChildren<SpriteRenderer>())
            {
                if (i == 0)
                {
                    sr.sortingOrder += 10;   // campione davanti
                }
                else
                {
                    Color c = sr.color;
                    c.a = 0.05f;              // gli altri quasi trasparenti
                    sr.color = c;
                }
            }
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
    
    public StickmanAgent GetFollowTarget()
    {
        if (agents.Count > 0 && !agents[0].isDead) return agents[0];

        StickmanAgent leader = null;
        foreach (var a in agents)
        {
            if (!a.isDead && (leader == null || a.rb.position.x > leader.rb.position.x))
                leader = a;
        }
        return leader;
    }
}
