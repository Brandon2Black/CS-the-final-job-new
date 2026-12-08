using UnityEngine;

public class EndWall : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
  //brandon johnathan baird is sooooooooo cute and spicy unlike kai - Matthew. >.< & Loli
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Do ending and loading new level logic..");
        }
    }
}
