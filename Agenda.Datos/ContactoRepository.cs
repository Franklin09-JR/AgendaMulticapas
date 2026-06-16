using Agenda.Entidades;

namespace Agenda.Datos
{
    public class ContactoRepository
    {
        public List<Contacto> ObtenerTodos()
        {
            return new List<Contacto>()
            {
                new Contacto
                {
                    Id = 1,
                    Nombre = "Juan",
                    Apellido = "Perez",
                    Telefono = "8091234567",
                    Correo = "juan@gmail.com"
                }
            };
        }
    }
}