using UnityEngine;

// Enemigo que camina de lado a lado y le quita vida al jugador al tocarlo.
public class Enemigo : MonoBehaviour
{
    public float velocidad = 1.5f;
    public float distancia = 2f;      // cuánto camina hacia cada lado desde donde empieza
    public int danio = 1;
    public Sprite[] pasos;            // sprites de la animación de caminar
    public float tiempoPorPaso = 0.2f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private float inicioX;
    private int direccion = 1;
    private float tiempo;
    private int paso;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        inicioX = transform.position.x;
    }

    void Update()
    {
        // Animación sencilla cambiando de sprite
        if (pasos.Length == 0) return;
        tiempo += Time.deltaTime;
        if (tiempo >= tiempoPorPaso)
        {
            tiempo = 0;
            paso = (paso + 1) % pasos.Length;
            sr.sprite = pasos[paso];
        }
    }

    void FixedUpdate()
    {
        float x = transform.position.x;
        if (x > inicioX + distancia) direccion = -1;
        else if (x < inicioX - distancia) direccion = 1;

        rb.linearVelocity = new Vector2(direccion * velocidad, rb.linearVelocity.y);
        sr.flipX = direccion < 0;
    }

    void OnCollisionEnter2D(Collision2D choque)
    {
        if (choque.collider.CompareTag("Player"))
        {
            // Avisa al jugador; si todavía no tiene un método RecibirDanio(int) no pasa nada.
            choque.collider.SendMessage("RecibirDanio", danio, SendMessageOptions.DontRequireReceiver);
            Debug.Log("El enemigo golpeó al jugador: -" + danio + " de vida");
            direccion = -direccion;
        }
        else if (Mathf.Abs(choque.GetContact(0).normal.x) > 0.5f)
        {
            // Chocó con una pared: se da la vuelta
            direccion = -direccion;
        }
    }
}
