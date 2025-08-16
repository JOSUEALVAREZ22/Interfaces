
namespace Interfaces
{
    public interface Irepositorio<T>
    {
        void Agregar(T item);
        IEnumerable<T> ObtenerTodos();
    }
}
