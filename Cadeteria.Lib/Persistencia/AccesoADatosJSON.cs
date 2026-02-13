//ESTA IMPLEMENTA INTERFAZ
//para que quede mas ordenado, cada CLASS deberia tener su propio archivo
using System.Text.Json;
using Cadeteria.Lib.Modelos;

namespace Cadeteria.Lib.Persistencia
{
     public class AccesoADatosJSON : IAccesoADatos
    {
        public List<Cadete> CargarCadetes(string rutaArchivo)
        {
            if (File.Exists(rutaArchivo))
            {
                string jsonTexto = File.ReadAllText(rutaArchivo);
                return JsonSerializer.Deserialize<List<Cadete>>(jsonTexto) ?? new List<Cadete>();
            }

            return new List<Cadete>();
        }

        public List<Pedido> CargarPedidos(string rutaArchivo)
        {
            if (File.Exists(rutaArchivo))
            {
                string jsonTexto = File.ReadAllText(rutaArchivo);
                return JsonSerializer.Deserialize<List<Pedido>>(jsonTexto) ?? new List<Pedido>();
            }

            return new List<Pedido>();
        }
    }
}

