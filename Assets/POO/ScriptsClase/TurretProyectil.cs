using Unity.FPS.Game;
using UnityEngine;

public class TurretProyectil : MonoBehaviour
{
    Vector3 originalPosition;
    Quaternion originalRotation;

    [SerializeField]
    float velocity;
    [SerializeField]
    float projectileDamage;


    private void Awake()
    {
        originalPosition = transform.position;
        originalRotation = transform.rotation;
    }
    private void OnEnable()
    {
        transform.position = originalPosition;
        transform.rotation = originalRotation;
    }

    private void OnDisable()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.forward * Time.deltaTime * velocity;
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            other.GetComponent<Health>().TakeDamage(projectileDamage, gameObject);
        }
        gameObject.SetActive(false);
    }
}
