using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts
{
    public class PowerUpFullHP : PowerUpBase
    {
        //public override void AplicarPowerUP(Jugador jugador)
        //{
        //    jugador.ResetHP();
        //    Destroy(gameObject);
        //}

        public override void interactuar(Jugador jugador)
        {
            jugador.ResetHP();
            Destroy(gameObject);
        }


    }
}
