using System;
using System.Collections.Generic;
using System.Text;

namespace PracticaCsharp
{
    public class CuentaAhorro : CuentaBancaria
    {
        
        public CuentaAhorro(string numeroCuenta)
        {
            NumeroCuenta = numeroCuenta;
        }

        public override void Retirar(decimal cantidad)
        {
            if (cantidad <= 0)
            {
                Console.WriteLine("La cantidad a retirar debe ser mayor que cero.");
            }else if (Saldo < cantidad )
            {
                Console.WriteLine("Fondos insuficientes para realizar el retiro.");
            }

            

            Saldo -= cantidad;
        }
    }  
}