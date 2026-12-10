using UnityEngine;

public enum EnemyType { Bat, FlyingEye, Goblin, Mimic, Mushroom, Rat, Skeleton, Slime }
public class EnemyLevelStats : MonoBehaviour
{
    public int level = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        level = PlayerPrefs.GetInt("CurrentLevel", 1);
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
            case 5: h = 12f; a = 8f; gold = Random.Range(9, 24); diamond = Random.Range(1, 6); break;
            case 6: h = 15f; a = 10f; gold = Random.Range(10, 26); diamond = Random.Range(2, 7); break;
            case 7: h = 18f; a = 12f; gold = Random.Range(11, 28); diamond = Random.Range(2, 8); break;
            case 8: h = 21f; a = 14f; gold = Random.Range(12, 30); diamond = Random.Range(2, 9); break;
            case 9: h = 24f; a = 16f; gold = Random.Range(13, 32); diamond = Random.Range(2, 10); break;
            case 10: h = 27f; a = 18f; gold = Random.Range(14, 34); diamond = Random.Range(2, 11); break;
            case 11: h = 30f; a = 20f; gold = Random.Range(15, 36); diamond = Random.Range(3, 12); break;
            case 12: h = 33f; a = 22f; gold = Random.Range(16, 38); diamond = Random.Range(3, 13); break;
            case 13: h = 36f; a = 24f; gold = Random.Range(17, 40); diamond = Random.Range(3, 14); break;
            case 14: h = 39f; a = 26f; gold = Random.Range(18, 42); diamond = Random.Range(3, 15); break;
            case 15: h = 42f; a = 28f; gold = Random.Range(19, 44); diamond = Random.Range(3, 16); break;
            case 16: h = 45f; a = 30f; gold = Random.Range(20, 46); diamond = Random.Range(4, 17); break;
            case 17: h = 48f; a = 32f; gold = Random.Range(21, 48); diamond = Random.Range(4, 18); break;
            case 18: h = 51f; a = 34f; gold = Random.Range(22, 50); diamond = Random.Range(4, 19); break;
            case 19: h = 54f; a = 36f; gold = Random.Range(23, 52); diamond = Random.Range(4, 20); break;
            case 20: h = 57f; a = 38f; gold = Random.Range(24, 54); diamond = Random.Range(4, 21); break;
            case 21: h = 60f; a = 40f; gold = Random.Range(25, 56); diamond = Random.Range(5, 22); break;
            case 22: h = 63f; a = 42f; gold = Random.Range(26, 58); diamond = Random.Range(5, 23); break;
            case 23: h = 66f; a = 44f; gold = Random.Range(27, 60); diamond = Random.Range(5, 24); break;
            case 24: h = 69f; a = 46f; gold = Random.Range(28, 62); diamond = Random.Range(5, 25); break;
            case 25: h = 72f; a = 48f; gold = Random.Range(29, 64); diamond = Random.Range(5, 26); break;
            case 26: h = 75f; a = 50f; gold = Random.Range(30, 66); diamond = Random.Range(6, 27); break;
            case 27: h = 78f; a = 52f; gold = Random.Range(31, 68); diamond = Random.Range(6, 28); break;
            case 28: h = 81f; a = 54f; gold = Random.Range(32, 70); diamond = Random.Range(6, 29); break;
            case 29: h = 84f; a = 56f; gold = Random.Range(33, 72); diamond = Random.Range(6, 30); break;
            case 30: h = 87f; a = 58f; gold = Random.Range(34, 74); diamond = Random.Range(6, 31); break;
        }

        return new Vector4(hp * h, atk * a, gold, diamond);
    }
}
