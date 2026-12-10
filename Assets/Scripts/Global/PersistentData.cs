using UnityEngine;

public class PersistentData : MonoBehaviour
{
    public GameObject globalStorer;

    public int roomNum = 0;
    
    void Awake()
    {
      DontDestroyOnLoad(globalStorer);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
