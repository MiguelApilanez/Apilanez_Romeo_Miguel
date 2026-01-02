using Unity.FPS.Gameplay;
using UnityEngine;

public class DoorMovement : MonoBehaviour
{
    [SerializeField]
    private float doorOpenUp;

    [SerializeField]
    private float doorOpenDistance = 2f;

    PlayerInputHandler playerInputHandler;

    bool isOpen;
    bool playerNearby;

    Vector3 closedPosition;
    Vector3 targetPosition;

    void Start()
    {
        playerInputHandler = FindFirstObjectByType<PlayerInputHandler>();
        closedPosition = transform.position;
        targetPosition = closedPosition + Vector3.up * doorOpenDistance;
    }

    void Update()
    {
        if (playerNearby && playerInputHandler != null && playerInputHandler.GetOpenCloseDoorInputDown())
        {
            isOpen = !isOpen;
        }

        OpenDoor();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            playerNearby = false;
            isOpen = false;
        }
    }
    public void OpenDoor()
    {
        if (isOpen)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, doorOpenUp * Time.deltaTime);
            if (Vector3.Distance(transform.position, targetPosition) < 0.001f)
            {
                //isOpen = false;
                Debug.Log("Puerta abierta completamente.");
            }
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, closedPosition, doorOpenUp * Time.deltaTime);
        }
    }
}
