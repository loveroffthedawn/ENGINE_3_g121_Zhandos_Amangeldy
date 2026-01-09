using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSpawnController : MonoBehaviour
{
    [SerializeField] private GameData gameData;
    [SerializeField] private CharacterFactory characterFactory;

    private float spawnTimer;
    private float gameTime;

    private int maxEnemies = 3;

    private List<Character> ActiveEnemies =>
        characterFactory.ActiveCharacters.FindAll(c => c.CharacterType == CharacterType.DefaultEnemy);

    private void Start()
    {
        spawnTimer = 0f;
        gameTime = 0f;
    }

    private void Update()
    {
        if (!GameManager.Instance.IsGameActive())
            return;

        float deltaTime = Time.deltaTime;
        gameTime += deltaTime;
        spawnTimer -= deltaTime;

        UpdateMaxEnemies();

        if (spawnTimer <= 0f && ActiveEnemies.Count < maxEnemies)
        {
            SpawnEnemy();
            spawnTimer = gameData.TimeBetweenEnemySpawn;
        }
    }

    private void UpdateMaxEnemies()
    {
        maxEnemies = 3 + Mathf.FloorToInt(gameTime / 60f);
    }

    private void SpawnEnemy()
    {
        Character enemy = characterFactory.GetCharacter(CharacterType.DefaultEnemy);

        Vector3 playerPos = characterFactory.Player.transform.position;
        float offsetX = Random.Range(gameData.MinSpawnOffset, gameData.MaxSpawnOffset);
        float offsetZ = Random.Range(gameData.MinSpawnOffset, gameData.MaxSpawnOffset);

        bool isPositiveX = Random.value > 0.5f;
        bool isPositiveZ = Random.value > 0.5f;

        enemy.transform.position = new Vector3(
            playerPos.x + (isPositiveX ? offsetX : -offsetX),
            0f,
            playerPos.z + (isPositiveZ ? offsetZ : -offsetZ)
        );

        enemy.gameObject.SetActive(true);
        enemy.Initialize();

        enemy.LiveComponent.OnCharacterDeath += OnEnemyDeath;
    }

    private void OnEnemyDeath(Character enemy)
    {
        enemy.gameObject.SetActive(false);
        characterFactory.ReturnCharacter(enemy);
        enemy.LiveComponent.OnCharacterDeath -= OnEnemyDeath;
    }
}
