using UnityEngine;

public class CharacterController : MonoBehaviour
{
    public Rigidbody2D rb;
    public float velocidade = 15f;
    public float pulo = 10f;
    private bool noChao = true;
    void Start()
    {

    }

    void Update()
    {
        if (Input.GetKey(KeyCode.D))
        {
            rb.velocity = new Vector2(velocidade, rb.velocity.y);
        }
        else if (Input.GetKey(KeyCode.A))
        {
            rb.velocity = new Vector2(-velocidade, rb.velocity.y);
        }
        else if (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D))
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
        }

        if (Input.GetKeyDown(KeyCode.Space) && noChao)
        {
            rb.velocity = new Vector2(rb.velocity.x, pulo);
            noChao = false;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.CompareTag("Chao"))
        {
            noChao = true;
        }
    }
    

}   
