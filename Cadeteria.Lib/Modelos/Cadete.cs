namespace Cadeteria.Lib.Modelos
{
     public class Cadete
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }

        public Cadete()
        {
            //JSON lo necesita.
        }
        public Cadete(int id, string nombre, string direccion, string telefono)
        {
            Id = id;
            Nombre = nombre;
            Direccion = direccion;
            Telefono = telefono;
        }
        public override string ToString()
        {
            return $"Cadete # {Id} | Nombre: {Nombre}";
        }
    }

}