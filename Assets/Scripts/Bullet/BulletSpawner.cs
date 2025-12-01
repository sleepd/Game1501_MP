using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    [SerializeField] Bullet bulletPrefab;
    [SerializeField] Transform player1;
    [SerializeField] Transform player2;
    [SerializeField] float spawnInterval = 1f;

    float timer;

    void Update()
    {
        if (spawnInterval <= 0f || bulletPrefab == null) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnForPlayer(player1);
            SpawnForPlayer(player2);
        }
    }

    void SpawnForPlayer(Transform player)
    {
        if (player == null) return;

        Vector3 spawnPos = new Vector3(player.position.x, transform.position.y, player.position.z);
        Quaternion facingDown = Quaternion.Euler(0f, 0f, 180f); // 让本地up朝下

        Instantiate(bulletPrefab, spawnPos, facingDown);
    }
}
