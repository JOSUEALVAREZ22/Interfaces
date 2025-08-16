

namespace Interfaces
{
    public interface IClienteRepositorio
    {
        void Agregar(string item);
        bool Eliminar(string item);

        List<string> ObtenerTodos();
    }
}
