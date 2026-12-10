using UnityEngine;
using TMPro;
public class EndWall : MonoBehaviour
{
    public PersistentData script;
    public TextMeshProUGUI roomText;
    public Transition transRef;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
  
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Do ending and loading new level logic..");
            script.roomNum += 1;
            roomText.text = "" + script.roomNum;
            transRef.TransitionToScene("MainScene");
        }
    }
}
