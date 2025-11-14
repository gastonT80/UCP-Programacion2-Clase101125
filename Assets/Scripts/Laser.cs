using Assets.Scripts;
using Unity.VisualScripting;
using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField] private float speed = 100f;
    private Rigidbody2D rigidbody2;
    [SerializeField] private int EnviarDamage = 2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        rigidbody2 = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void FixedUpdate()
    {
        rigidbody2.linearVelocity = new Vector2(0f, speed * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //if (collision.transform.CompareTag("Meteor"))
        //{
        //    Meteoro meteoro = collision.GetComponent<Meteoro>();
        //    if (meteoro != null)
        //    {
        //        meteoro.RecibirDanio(EnviarDamage);
        //    }

        //}
        //else if (collision.transform.CompareTag("Square"))
        //{
        //    Square square = collision.GetComponent<Square>();
        //    if (square != null)
        //    {
        //        square.RecibirDanio(EnviarDamage);
        //    }

        //}
        IDamageable damageable=collision.GetComponent<IDamageable>();
        if (damageable != null) 
        {
            damageable.RecibirDamage(EnviarDamage);
        }

        Destroy(gameObject);
    }

}
