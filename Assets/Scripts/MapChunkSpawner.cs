using UnityEngine;
using System.Collections.Generic;

public class MapChunkSpawner : MonoBehaviour
{
    [Header("설정")]
    public GameObject mapChunkPrefab;
    public Transform player;                // 플레이어 Transform
    public float chunkLength = 42f;  // 청크 간 Z 간격
    public float initialSpawnDistance = 90f;  // 처음 스폰까지 플레이어가 이동해야 할 거리
    public float spawnDistance = 50f;  // 이후 스폰까지 플레이어가 이동해야 할 거리
    public int keepCount = 5;    // 씬에 유지할 청크 개수

    private float currentZ;                  // 다음 스폰할 청크의 Z 위치
    private float lastPlayerZ;               // 마지막 스폰 시점의 플레이어 Z
    private bool initialSpawned = false;    // 첫 스폰 플래그
    private Queue<GameObject> chunks = new Queue<GameObject>();

    void Start()
    {
        if (player == null)
            player = GameObject.FindWithTag("Player")?.transform;

        // 기준이 될 플레이어 Z 저장
        lastPlayerZ = player.position.z;
        // currentZ 초기값: 플레이어 앞 62 유닛 위치 (필요에 따라 변경)
        currentZ = lastPlayerZ + 62f;

        // 시작하자마자 keepCount개 미리 생성
        for (int i = 0; i < 5; i++)
            SpawnChunk();
    }

    void Update()
    {
        if (player == null) return;

        float deltaZ = player.position.z - lastPlayerZ;

        // 1) 첫 스폰
        if (!initialSpawned && deltaZ >= 90f)
        {
            SpawnChunk();
            lastPlayerZ += 90f;
            initialSpawned = true;
        }
        // 2) 이후 스폰
        else if (initialSpawned && deltaZ >= 50f)
        {
            SpawnChunk();
            lastPlayerZ += 50f;
        }
    }
    void SpawnChunk()
    {
        // 1) 청크 생성 & 큐에 넣기
        Vector3 spawnPos = new Vector3(0f, 1f, currentZ);
        var chunk = Instantiate(mapChunkPrefab, spawnPos, Quaternion.identity);
        chunks.Enqueue(chunk);

        // 2) 너무 많으면 오래된 것 제거
        if (chunks.Count > 5)
            Destroy(chunks.Dequeue());

        Debug.Log($"[MapChunkSpawner] Spawn at Z={currentZ}");

        // 3) 다음 스폰 위치 갱신
        currentZ += 42f;
    }
}
