using UnityEngine;

public enum Posicion
{
    horizontal,
    vertical
}

public class MovingPlatform : MonoBehaviour
{
    [SerializeField]
    float distancia;
    [SerializeField]
    Transform puntoA;
    [SerializeField]
    Transform puntoB;

    float movementAlpha;
    bool puntoAQueTalpuntoB;

    [SerializeField] Posicion posicion;
    

    private void Awake()
    {
        movementAlpha = 0.5f;
        puntoAQueTalpuntoB = true;
    }

    // Update is called once per frame
    void Update()
    {
        movementAlpha += Time.deltaTime;

        if (movementAlpha >= 1)
        {
            puntoAQueTalpuntoB = !puntoAQueTalpuntoB;
            movementAlpha = 0;
        }

        if(puntoAQueTalpuntoB)
        {
            transform.position = Vector3.Lerp(puntoA.position, puntoB.position, movementAlpha);
        }
        else
        {
            transform.position = Vector3.Lerp(puntoB.position, puntoA.position, movementAlpha);
        }
    }
    private void OnValidate()
    {
        if(posicion == Posicion.horizontal)
        {
            puntoB.position = transform.position + new Vector3(0, 0, distancia / 2);
            puntoA.position = transform.position - new Vector3(0, 0, distancia / 2);
        }
        else
        {
            puntoB.position = transform.position + new Vector3(0, distancia / 2, 0);
            puntoA.position = transform.position - new Vector3(0, distancia /2, 0);
        }     
    }
}
