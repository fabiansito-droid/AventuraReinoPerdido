
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Configuracion del movimiento")]
    public float velocidad = 5f;
    public float fuerzaSalto = 12f;

    [Header("Deteccion del suelo")]
    public Transform detectorSuelo;
    public float distanciaSuelo = 0.2f;
    public LayerMask capaSuelo;

    private Rigidbody2D rb;
    private float movimientoHorizontal;
    private bool estaEnSuelo;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Leer las teclas de movimiento
        movimientoHorizontal = Input.GetAxisRaw("Horizontal");

        // Detectar si el personaje esta tocando el suelo
        estaEnSuelo = Physics2D.OverlapCircle(
            detectorSuelo.position,
            distanciaSuelo,
            capaSuelo
        );

        // Saltar con la barra espaciadora
        if (Input.GetKeyDown(KeyCode.Space) && estaEnSuelo)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                fuerzaSalto
            );
        }
    }

    void FixedUpdate()
    {
        // Mover al personaje horizontalmente
        rb.linearVelocity = new Vector2(
            movimientoHorizontal * velocidad,
            rb.linearVelocity.y
        );
    }

    void OnDrawGizmosSelected()
    {
        if (detectorSuelo != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(
                detectorSuelo.position,
                distanciaSuelo
            );
        }
    }
}
