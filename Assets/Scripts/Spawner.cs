using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Spawner : MonoBehaviour
{
    private List<SpawnPoint> spawnPointList;
    private readonly List<Character> spawnedCharacter = new List<Character>();
    private bool hasSpawned;
    private bool completed;
    public UnityEvent AllSpawnedEnemyEliminated;
    public int AliveCount
    {
        get
        {
            int count = 0;
            foreach (Character c in spawnedCharacter)
                if (c != null && c.CurrentState != Character.CharacterState.Dead) count++;
            return count;
        }
    }
    private void Awake()
    {
        spawnPointList = new List<SpawnPoint>(transform.parent.GetComponentsInChildren<SpawnPoint>());
    }
    private void Update()
    {
        if (!hasSpawned || completed) return;
        for (int i = spawnedCharacter.Count - 1; i >= 0; i--)
        {
            Character c = spawnedCharacter[i];
            if (c == null || c.CurrentState == Character.CharacterState.Dead)
            {
                if (c != null) GameSession.CountEnemy();
                spawnedCharacter.RemoveAt(i);
            }
        }
        if (spawnedCharacter.Count == 0)
        {
            completed = true;
            AllSpawnedEnemyEliminated?.Invoke();
        }
    }
    public void SpawnCharacters()
    {
        if (hasSpawned) return;
        hasSpawned = true;
        foreach (SpawnPoint point in spawnPointList)
        {
            if (point.EnemyToSpawn == null) continue;
            GameObject enemy = Instantiate(point.EnemyToSpawn, point.transform.position, point.transform.rotation);
            Character character = enemy.GetComponent<Character>();
            if (character != null) spawnedCharacter.Add(character);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) SpawnCharacters();
    }
}
