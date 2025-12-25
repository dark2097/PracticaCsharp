using PracticaCsharp;

Console.WriteLine("#######");
Console.WriteLine("Iniciando App");

var ahorro = new CuentaAhorro("AH-001");
ahorro.MostrarSaldo();
ahorro.Depositar(1000);
ahorro.MostrarSaldo();
ahorro.Retirar(500m);   // Debe funcionar
ahorro.MostrarSaldo();
Console.WriteLine("quiero retirar 600");
ahorro.Retirar(600m);   // Debe dar error (no hay suficiente)
ahorro.MostrarSaldo();
Console.WriteLine();

var corriente = new CuentaCorriente("CC-001");
corriente.MostrarSaldo();
corriente.Depositar(500m);
corriente.Retirar(1000m); // Debe funcionar (sobregiro)
corriente.MostrarSaldo();
corriente.Retirar(600m);  // Debe dar error (supera sobregiro)
corriente.MostrarSaldo();

Console.WriteLine("Finalizando App");
Console.ReadLine();