
using Interfaces;


Console.WriteLine("INTERFACES");


IClienteRepositorio clienteRepositorio = new ClienteRepositorio();

clienteRepositorio.Agregar("Juan");
clienteRepositorio.Agregar("Ana");
clienteRepositorio.Agregar("Pedro");

Console.WriteLine("Listado actual");

foreach(var item in clienteRepositorio.ObtenerTodos()) { 
    Console.WriteLine(item);
}

clienteRepositorio.Eliminar("Juan");

Console.WriteLine("Listado despues de eliminar");

foreach (var item in clienteRepositorio.ObtenerTodos())
{
    Console.WriteLine(item);
}

Console.WriteLine("INTERFACES GENERICAS");

Irepositorio<string> repofrutas = new Repositorio<string>();
repofrutas.Agregar("Pera");
repofrutas.Agregar("Piña");
repofrutas.Agregar("Fresa");

foreach (var item in repofrutas.ObtenerTodos())
    Console.WriteLine($"Fruta: item)");



Irepositorio<Cliente> repocliente = new Repositorio<Cliente>();
repocliente.Agregar(new Cliente { Id = 1, Nombre = "Juan Perez" });
repocliente.Agregar(new Cliente { Id = 1, Nombre = "Ana Perez" });


foreach (var item in repocliente.ObtenerTodos())
    Console.WriteLine($"Cliente: item.Nombre)");

Console.Read();

class Cliente { 

    public int Id { get; set; }

    public string Nombre { get; set; }


}