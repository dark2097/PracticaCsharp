using System;
using System.Collections.Generic;
using System.Text;

namespace PracticaCsharp
{
    public abstract class CuentaBancaria
    {
        public decimal Saldo { get; set; }
        public string NumeroCuenta { get; set; } 

        public void Depositar(decimal cantidad)
        {
            if (cantidad <= 0)
            {
                Console.WriteLine("La cantidad a depositar debe ser mayor que cero.");
            }
           Saldo += cantidad;
        }

        public abstract void Retirar(decimal cantidad);

        public void MostrarSaldo()
        {
            Console.WriteLine($"El saldo de la cuenta {NumeroCuenta} es: {Saldo:C}");
        }


    }
}
