using UnityEngine;
using System.Collections.Generic;

public class Skill : MonoBehaviour
{
    private Player player;

    public GameObject impactEffect;

    private HashSet<int> hitEnemies = new HashSet<int>();

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.GetComponent<Player>();
        }
    }

    void Update()
    {
        if (player == null)
        {
            Destroy(gameObject);
            return;
        }

        if (transform.position.x > player.transform.position.x + 5 || transform.position.x < player.transform.position.x - 5)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (player == null) return;

        EnemyThuong enemy = collision.GetComponentInParent<EnemyThuong>();

        if (enemy != null)
        {
            if (!hitEnemies.Add(enemy.GetInstanceID())) return;

            ShowImpact(enemy.transform.position);

            enemy.TakeDamage(player.ATKplayer * 10, false);

            return;
        }

        EnemyBoss boss = collision.GetComponentInParent<EnemyBoss>();

        if (boss != null)
        {
            if (!hitEnemies.Add(boss.GetInstanceID())) return;

            ShowImpact(boss.transform.position);

            boss.TakeDamage(player.ATKplayer * 10, false);
        }
    }

    private void ShowImpact(Vector3 position)
    {
        if (impactEffect != null)
        {
            GameObject effect = Instantiate(impactEffect, position, Quaternion.identity);

            Destroy(effect, 1f);
        }
    }
}
