using System;
using System.Collections.Generic;
using System.Text;

namespace PracticaCsharp
{
    public class CuentaCorriente : CuentaBancaria
    {
        
        public CuentaCorriente(string numeroCuenta)
        {
            NumeroCuenta = numeroCuenta;
        }

        public override void Retirar(decimal cantidad)
        {
            if (cantidad <= -1000m)
            {
                Console.WriteLine("La cantidad a retirar debe ser mayor que cero.");
            }
            else if (cantidad > Saldo)
            {
                Console.WriteLine("Fondos insuficientes para realizar el retiro.");
            }
            else
            {
                Saldo -= cantidad;
            }                                               
        }
    }
}
