using UnityEngine;

public enum EnemyType { Bat, FlyingEye, Goblin, Mimic, Mushroom, Rat, Skeleton, Slime }
public class EnemyLevelStats : MonoBehaviour
{
    public int level = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Vector4 GetStats(EnemyType type)
    {
        float hp = 100f;
        float atk = 10f;
        switch (type)
        {
            case EnemyType.Slime:
                hp = 80f;
                atk = 10f;
                break;

            case EnemyType.Rat:
                hp = 120f;
                atk = 15f;
                break;

            case EnemyType.FlyingEye:
                hp = 160f;
                atk = 20f;
                break;

            case EnemyType.Mimic:
                hp = 200f;
                atk = 25f;
                break;

            case EnemyType.Mushroom:
                hp = 240f;
                atk = 30f;
                break;

            case EnemyType.Bat:
                hp = 280f;
                atk = 35f;
                break;

            case EnemyType.Goblin:
                hp = 320f;
                atk = 40f;
                break;

            case EnemyType.Skeleton:
                hp = 360f;
                atk = 45f;
                break;
        }

        float h = 1f;
        float a = 1f;
        float gold = 0;
        float diamond = 0;

        switch (level)
        {
            case 1: h = 1f; a= 1f; gold = Random.Range(5, 15); diamond = Random.Range(1, 2); break;
            case 2: h = 3f; a = 2f; gold = Random.Range(6, 18); diamond = Random.Range(1, 3); break;
            case 3: h = 6f; a = 4f; gold = Random.Range(7, 20); diamond = Random.Range(1, 4); break;
            case 4: h = 9f; a = 6f; gold = Random.Range(8, 22); diamond = Random.Range(1, 5); break;

            case 6: h = 12f; a = 8f; gold = Random.Range(9, 24); diamond = Random.Range(1, 6); break;
            case 7: h = 15f; a = 10f; gold = Random.Range(10, 26); diamond = Random.Range(1, 7); break;
            case 8: h = 18f; a = 12f; gold = Random.Range(11, 28); diamond = Random.Range(1, 8); break;
            case 9: h = 21f; a = 14f; gold = Random.Range(12, 30); diamond = Random.Range(1, 9); break;

            case 11: h = 24f; a = 16f; gold = Random.Range(13, 32); diamond = Random.Range(2, 10); break;
            case 12: h = 27f; a = 18f; gold = Random.Range(14, 34); diamond = Random.Range(2, 11); break;
            case 13: h = 30f; a = 20f; gold = Random.Range(15, 36); diamond = Random.Range(2, 12); break;
            case 14: h = 33f; a = 22f; gold = Random.Range(16, 38); diamond = Random.Range(2, 13); break;

            case 16: h = 36f; a = 24f; gold = Random.Range(17, 40); diamond = Random.Range(2, 14); break;
            case 17: h = 39f; a = 26f; gold = Random.Range(18, 42); diamond = Random.Range(2, 15); break;
            case 18: h = 42f; a = 28f; gold = Random.Range(19, 44); diamond = Random.Range(2, 16); break;
            case 19: h = 45f; a = 30f; gold = Random.Range(20, 46); diamond = Random.Range(2, 17); break;
        }

        return new Vector4(hp * h, atk * a, gold, diamond);
    }
}
