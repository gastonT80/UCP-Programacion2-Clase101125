using System;
using System.Collections.Generic;
using UnityEngine;  
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts
{
    public class PowerUpXp : PowerUpBase
    {
        //public override void AplicarPowerUP(Jugador jugador)
        //{
        //    Debug.Log("EXPERIENCIA RECIBIDA");
        //    Destroy(gameObject);
        //}

        public override void interactuar(Jugador jugador)
        {
            Debug.Log("EXPERIENCIA RECIBIDA");
            Destroy(gameObject);
        }
    }
}
