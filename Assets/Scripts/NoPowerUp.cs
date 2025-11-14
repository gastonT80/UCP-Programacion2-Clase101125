using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts
{
    public class NoPowerUp : MonoBehaviour, IInteractuar,IDamageable
    {
        public void interactuar(Jugador jugador)
        {
            Debug.Log("no hay power UP!!!!!!!");
        }

        public void RecibirDamage(int damage)
        {
            Destroy(gameObject);
        }
    }
}
