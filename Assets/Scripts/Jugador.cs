using Assets.Scripts;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Jugador : MonoBehaviour
{

    private int initialHP;
    private int hitpoint;
    [SerializeField] private GameObject Laser;
    [SerializeField] private Transform PosicionL;

    private Rigidbody2D rb;
    private Vector2 direccion;

    public float velocidad = 5f;
    
    void Start()
    {
        initialHP = hitpoint;
    }

  
    void Update()
    {
     
    }

    public void ResetHP()
    {
        hitpoint = initialHP;
        Debug.Log("HP restaurados a " + hitpoint);
    }


    private void Awake()
    {
        rb=GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        Vector2 movimiento = new Vector2(direccion.x, direccion.y);
        rb.MovePosition(rb.position + movimiento * velocidad * Time.fixedDeltaTime);

    }

    public void Mover(InputAction.CallbackContext context)
    {
        direccion=context.ReadValue<Vector2>();
    }

    public void OnShoot(InputAction.CallbackContext context)
    {
        Instantiate (Laser, PosicionL.position , Quaternion.identity);

    }
 


    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Trigger con " + collision.transform.name);

        if (collision.transform.CompareTag("Meteor"))
        {
            Destroy(collision.transform.gameObject);
            Destroy(this.gameObject);

        }
        //else if (collision.transform.CompareTag("PowerUp"))
        //{
        //    if (collision.TryGetComponent<PowerUpBase>(out var powerUp))
        //    {
        //        powerUp.AplicarPowerUP(this);
        //    }
        //}
        //else if (collision.transform.CompareTag("NoPowerUp"))
        //{
        //    Destroy(collision.transform.gameObject);
        //    Debug.Log("Tocando un No Power up");
        //}
        IInteractuar interac=collision.GetComponent<IInteractuar>();
        if (interac != null) 
        {
            interac.interactuar(this);
        }

    }
}
