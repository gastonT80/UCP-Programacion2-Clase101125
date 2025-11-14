using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts
{
    public abstract class PowerUpBase : MonoBehaviour, IInteractuar
    {
      //  public abstract void AplicarPowerUP(Jugador jugador);

        public abstract void interactuar(Jugador jugador);
      
    }
}
