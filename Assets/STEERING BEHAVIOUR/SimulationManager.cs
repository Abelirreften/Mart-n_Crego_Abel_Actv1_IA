using System.Collections.Generic;
using UnityEngine;

public class SimulationManager : MonoBehaviour
{
    public static SimulationManager Instance { get; private set; }

    [Header("Prefabs & References")]
    public GameObject civilianPrefab;
    public GameObject criminalPrefab;
    public GameObject policePrefab;
    public Transform exitDoor;

    [Header("Levels")]
    public GameObject[] levels;
    public int currentLevelIndex = 0;

    [Header("Agent Counts")]
    [Range(0, 30)] public int civilianCount = 8;
    [Range(0, 15)] public int criminalCount = 2;
    [Range(0, 15)] public int policeCount = 2;

    public int EscapedCount { get; private set; }
    public int CapturedCount { get; private set; }
    public int ArrestedCount { get; private set; }

    private readonly List<GameObject> spawnedAgents = new List<GameObject>();
    private Transform agentsRoot;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        // Clear any pre-placed scene agents so SimulationManager owns the active wave
        GameObject existingAgents = GameObject.Find("Agents");
        if (existingAgents != null)
        {
            Destroy(existingAgents);
        }

        RestartSimulation();
    }

    public void SelectLevel(int levelIndex)
    {
        if (levels == null || levels.Length == 0)
        {
            return;
        }

        currentLevelIndex = Mathf.Clamp(levelIndex, 0, levels.Length - 1);
        RestartSimulation();
    }

    public void RestartSimulation()
    {
        EscapedCount = 0;
        CapturedCount = 0;
        ArrestedCount = 0;

        if (levels != null)
        {
            for (int i = 0; i < levels.Length; i++)
            {
                if (levels[i] != null)
                {
                    levels[i].SetActive(i == currentLevelIndex);
                }
            }
        }

        ClearSpawnedAgents();

        if (agentsRoot == null)
        {
            GameObject root = new GameObject("Agents");
            agentsRoot = root.transform;
        }

        SpawnWave(civilianPrefab, civilianCount, new Vector3(-12.5f, 1f, -7.5f), new Vector3(-8f, 1f, 7.5f), "Civilian", true);
        SpawnWave(criminalPrefab, criminalCount, new Vector3(-3.5f, 1f, -7.5f), new Vector3(1.5f, 1f, 7.5f), "Criminal", false);
        SpawnWave(policePrefab, policeCount, new Vector3(9f, 1f, -7.5f), new Vector3(12.5f, 1f, 7.5f), "Police", false);
    }

    private void SpawnWave(GameObject prefab, int count, Vector3 minBounds, Vector3 maxBounds, string prefix, bool setExitTarget)
    {
        if (prefab == null || count <= 0)
        {
            return;
        }

        for (int i = 0; i < count; i++)
        {
            Vector3 pos = FindFreeSpawnPosition(minBounds, maxBounds);
            GameObject agent = Instantiate(prefab, pos, Quaternion.identity, agentsRoot);
            agent.name = $"{prefix}_{i + 1}";

            if (setExitTarget && exitDoor != null)
            {
                ArriveBehaviour arrive = agent.GetComponent<ArriveBehaviour>();
                if (arrive != null)
                {
                    arrive.SetTarget(exitDoor);
                }
            }

            spawnedAgents.Add(agent);
        }
    }

    private Vector3 FindFreeSpawnPosition(Vector3 minBounds, Vector3 maxBounds)
    {
        for (int attempt = 0; attempt < 25; attempt++)
        {
            float x = Random.Range(minBounds.x, maxBounds.x);
            float z = Random.Range(minBounds.z, maxBounds.z);
            Vector3 candidate = new Vector3(x, 1f, z);

            Collider[] overlaps = Physics.OverlapSphere(candidate, 0.7f, ~0, QueryTriggerInteraction.Ignore);
            bool blocked = false;
            foreach (var col in overlaps)
            {
                if (col.gameObject.name.Contains("Floor"))
                {
                    continue;
                }
                blocked = true;
                break;
            }

            if (!blocked)
            {
                return candidate;
            }
        }

        return new Vector3(
            Random.Range(minBounds.x, maxBounds.x),
            1f,
            Random.Range(minBounds.z, maxBounds.z)
        );
    }

    private void ClearSpawnedAgents()
    {
        foreach (var agent in spawnedAgents)
        {
            if (agent != null)
            {
                Destroy(agent);
            }
        }
        spawnedAgents.Clear();
    }

    public void NotifyCivilianEscaped() => EscapedCount++;
    public void NotifyCivilianCaptured() => CapturedCount++;
    public void NotifyCriminalArrested() => ArrestedCount++;
}
