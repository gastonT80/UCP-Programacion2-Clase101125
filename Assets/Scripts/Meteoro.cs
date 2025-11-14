using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts
{
    public class Meteoro:MonoBehaviour, IDamageable 
    {
        [SerializeField] private float hp = 15;

        public void RecibirDamage(int damage)
        {
            hp = Mathf.Clamp(hp - damage, 0, hp);
            if (hp == 0)
            {
                Destroy(gameObject);
            }

            Debug.Log("Meteorito destruido!!!!!");
        }

        //public void RecibirDanio(int damage)
        //{
        //    hp = Mathf.Clamp(hp - damage, 0, hp);
        //    if (hp == 0)
        //    {
        //        Destroy(gameObject);
        //    }
        //}
    }
}
