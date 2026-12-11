
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Configuracion del movimiento")]
    public float velocidad = 2f;

    [Header("Limites del recorrido")]
    public float limiteIzquierdo = 1f;
    public float limiteDerecho = 5f;

    private Rigidbody2D rb;
    private int direccion = 1;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // Cambiar de direccion al llegar a los limites
        if (rb.position.x >= limiteDerecho)
        {
            direccion = -1;
        }
        else if (rb.position.x <= limiteIzquierdo)
        {
            direccion = 1;
        }

        // Mover al enemigo
        Vector2 movimiento = new Vector2(
            direccion * velocidad * Time.fixedDeltaTime,
            0f
        );

        rb.MovePosition(rb.position + movimiento);
    }
}
