namespace Cadeteria.Lib.Modelos
{
    public class Cliente
    {
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string DatosReferenciaDireccion { get; set; }

        public Cliente()
        {
            //JSON lo necesita
        }

        public Cliente(string nombre, string direccion, string telefono, string referencia)
        {
            Nombre = nombre;
            Direccion = direccion;
            Telefono = telefono;
            DatosReferenciaDireccion = referencia;
        }
    }
}