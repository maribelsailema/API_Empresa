

namespace Domain.Entities
{
    public class Estudiante
    {
        public int Id { get; set; }   // se autogenera en la base de datos

        public string Cedula { get; set; } = string.Empty;

        public string Nombres { get; set; } = string.Empty;

        public string Apellidos { get; set; } = string.Empty;

        public string LugarVive { get; set; } = string.Empty;

        public int Edad { get; set; }
    }

}
