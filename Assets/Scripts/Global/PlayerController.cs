using UnityEngine;

public class PlayerController : MonoBehaviour
{

    string turnedState;
    public float speed;
    //Vector3 movement;
    bool rotate;
    bool isRotating;
    int rotation;
    
    bool move;
    bool isMoving = false;
    int movement;


    bool wallBehind;
    bool wallInFront;
    bool raycastDB;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        raycastDB = false;
    }
    void Update()
    {
        float moveForward = Input.GetAxisRaw("Vertical");

       // movement = new Vector3(0f, 0f, moveForward);

      //  movement = movement * speed * Time.deltaTime;

       // transform.position += movement;

        //turning logic
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            rotate = true;
            Turn("Right");
        }
         if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            rotate = true;
            Turn("Left");
        }


        //moving logic
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            move = true;
            Move("Forward");
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            move = true;
            Move("Back");
        }

    }

    async void Move(string Direction)
    {
        if(move && !isRotating)
        {
                //fix crash with raycast, i assume it has to do with the amount of times it's being ran.
            wallBehind = Physics.Raycast(transform.position, transform.forward * -1, 2);
            wallInFront = Physics.Raycast(transform.position, transform.forward, 2);
            raycastDB = true;
         
                //Vector3 initialPosition = transform.position;
                //gta6 = true; - jeremy.
            isMoving = true;
            while(move)
            {
                if (Direction == "Forward" && !wallInFront)
                {
                    transform.Translate(Vector3.forward);
                    movement += 1;

                    if(movement >= 5)
                        {
                            move = false;
                            movement = 0;
                            isMoving = false;
                           raycastDB = false;
                        }
                    await Awaitable.WaitForSecondsAsync(0.02f);
                }   

                if (Direction == "Back" && !wallBehind)
                {
                    transform.Translate(Vector3.back);
                    movement -= 1;

                    if(movement <= -5)
                    {
                        move = false;
                        movement = 0;
                        isMoving = false;
                       raycastDB = false;
                    }
                    await Awaitable.WaitForSecondsAsync(0.02f);
                }
            await Awaitable.WaitForSecondsAsync(0.001f);
            }
            wallBehind = false;
            wallInFront = false;
        }
    }


    async void Turn(string Direction)
    {
        if(rotate && !isRotating)
        {
            isRotating = true;
while(rotate)
     {
        if (Direction == "Right")
        {
         transform.rotation *= Quaternion.Euler(0,10,0);
          rotation += 10;

       if(rotation >= 90)
          {
           rotate = false;
           rotation = 0;
           isRotating = false;
          }
     await Awaitable.WaitForSecondsAsync(0.03f);
        }

         if (Direction == "Left")
        {
         transform.rotation *= Quaternion.Euler(0,-10,0);
          rotation -= 10;

       if(rotation <= -90)
          {
           rotate = false;
           rotation = 0;
           isRotating = false;
          }
  await Awaitable.WaitForSecondsAsync(0.03f);
        }

     }
        }
     
    }
}
