using UnityEngine;

public class PointShowButton : MonoBehaviour
{
    public GameObject[] Button;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            for (int i = 0; i < Button.Length; i++)
            {
                Button[i].SetActive(true);
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            for (int i = 0; i < Button.Length; i++)
            {
                if (Button[i] != null)
                {
                    Button[i].SetActive(false);
                }
            }
        }
    }
}
