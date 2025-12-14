using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoPlayerController : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 2.5f;

    private Vector3 moveDirection;

    [SerializeField]
    private GameObject TailChild;

    // Take Controls to move or not move gameobject in both directions according to boundary touch
    private int LeftDir = -1, RightDir = 1, UpDir = 1, DownDir = -1;

    // Storing TailChildren
    List<GameObject> childList = new List<GameObject>();

    // Storing PrevPosition
    Vector3 prevPosition;

    // Setting Sprite Order
    int orderInLayer = 0;

    // Coroutine Method Call Time
    [SerializeField]
    float methodCallTime = 0.02f;

    // Start is called before the first frame update
    void Start()
    {
        moveDirection = new Vector3(1, 0, 0);
        StartCoroutine(SpacingInTailNodes());
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetAxisRaw("Horizontal") == 1)
        {
            LeftDir = -1; // left move permission allowed
            moveDirection = new Vector3(RightDir, 0, 0);
        }
        else if (Input.GetAxisRaw("Horizontal") == -1)
        {
            RightDir = 1; // right move permission allowed
            moveDirection = new Vector3(LeftDir, 0, 0);
        }
        else if (Input.GetAxisRaw("Vertical") == 1)
        {
            DownDir = -1; // down move permission allowed
            moveDirection = new Vector3(0, UpDir, 0);
        }
        else if (Input.GetAxisRaw("Vertical") == -1)
        {
            UpDir = 1; // up move permission allowed
            moveDirection = new Vector3(0, DownDir, 0);
        }

    }

    // Coroutine To Implement Space between TailNodes
    IEnumerator SpacingInTailNodes()
    {
        while (true)
        {
            prevPosition = transform.position;
            transform.position += moveDirection * moveSpeed * methodCallTime;

            if (prevPosition != transform.position)
            {
                Debug.Log("Testing OK");
                ChildsFollow(prevPosition);

            }
            yield return new WaitForSeconds(methodCallTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "RightBoundary")
        {
            RightDir = 0; // more right move permission denied
            moveDirection = new Vector3(0, 0, 0);
        }
        else if (collision.gameObject.name == "LeftBoundary")
        {
            LeftDir = 0; // more left move permission denied
            moveDirection = new Vector3(0, 0, 0);
        }
        else if (collision.gameObject.name == "UpperBoundary")
        {
            UpDir = 0; // more up move permission denied
            moveDirection = new Vector3(0, 0, 0);
        }
        else if (collision.gameObject.name == "LowerBoundary")
        {
            DownDir = 0; // more down move permission denied
            moveDirection = new Vector3(0, 0, 0);
        }

        if (collision.gameObject.CompareTag("Fruits"))
        {

            GameObject child = Instantiate(TailChild);
            orderInLayer -= 1;
            child.GetComponent<SpriteRenderer>().sortingOrder = orderInLayer;
            AddChild(child);

            //Getting Fruit Color Which is Eated By Player
            Color changingColor = collision.gameObject.GetComponent<SpriteRenderer>().color;

            //Changing Tail Color
            ChangeTailColor(changingColor);
        }

    }

    // Change Color of Tail
    public void ChangeTailColor(Color changingColor)
    {
        foreach (GameObject child in childList)
        {
            child.GetComponent<SpriteRenderer>().color = changingColor;
        }
    }

    // Adding TailChild To List
    void AddChild(GameObject child)
    {
        childList.Add(child);
    }

    // For Follow Head of Snake
    void ChildsFollow(Vector3 prevPosition)
    {
        foreach (GameObject child in childList)
        {
            Vector3 FollowPosition = prevPosition;
            prevPosition = child.transform.position;
            child.transform.position = FollowPosition;
        }
        Debug.Log("Tester");
    }

}

