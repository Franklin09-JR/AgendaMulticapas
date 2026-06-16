using Agenda.Datos;
using Agenda.Entidades;

namespace Agenda.Negocio
{
    public class ContactoService
    {
        private readonly ContactoRepository _repository;

        public ContactoService()
        {
            _repository = new ContactoRepository();
        }

        public List<Contacto> ObtenerTodos()
        {
            return _repository.ObtenerTodos();
        }
    }
}