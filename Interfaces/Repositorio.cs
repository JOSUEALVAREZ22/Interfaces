

namespace Interfaces
{
    public class Repositorio<T> : Irepositorio<T>
    {
        private List<T> _list = new();
        public void Agregar(T item) { _list.Add(item); }


        public IEnumerable<T> ObtenerTodos() => _list;
        
    }
}
