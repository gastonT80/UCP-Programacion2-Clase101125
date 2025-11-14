using System;
using System.Collections.Generic;
 
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;


namespace Assets.Scripts
{
    public class PowerUpPoints : PowerUpBase
    {
        //public override void AplicarPowerUP(Jugador jugador)
        //{
        //    Debug.Log("PUNTOS RECIDOS");
        //    Destroy(gameObject);
        //}

        public override void interactuar(Jugador jugador)
        {
            Debug.Log("PUNTOS RECIDOS");
            Destroy(gameObject);
        }
    }
}
