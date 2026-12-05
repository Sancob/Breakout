using Unity.U2D.Physics;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private int limiteX = 23;
    [SerializeField] private float speed = 0.9f; 

    new Transform transform;
    Vector3 mousePos2D;
    Vector3 mousePos3D;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        transform = this.gameObject.transform;
    }

    // Update is called once per frame
    void Update()
    {
        //Input System Clásico (Cambiar en Edit -> Project Settings -> Input Manager)

        //mousePos2D = Input.mousePosition;
        //mousePos2D.z = Camera.main.transform.position.z;
        //mousePos3D = Camera.main.ScreenToWorldPoint(mousePos2D);

        /*if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Translate(Vector3.down * speed * Time.deltaTime);
            // Mover a la derecha
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Translate(Vector3.up * speed * Time.deltaTime);
            //Mover a la izquierda
        }*/

        transform.Translate(Input.GetAxis("Horizontal") * Vector3.down * speed * Time.deltaTime);

        // La palabra this hace referencia a sacar la posición del objeto que tiene este script, en este caso el jugador
        Vector3 pos = transform.position;
        //pos.x = mousePos3D.x;

        if(pos.x < -limiteX)
        {
            pos.x = -limiteX;
        }
        else if(pos.x > limiteX)
        {
            pos.x = limiteX;
        }

        transform.position = pos;
    }
}
