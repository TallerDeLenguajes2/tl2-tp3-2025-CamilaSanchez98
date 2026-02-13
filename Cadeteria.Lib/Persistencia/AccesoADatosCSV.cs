using System.Text.Json;
using Cadeteria.Lib.Modelos;

namespace Cadeteria.Lib.Persistencia
{
    public class AccesoADatosCSV : IAccesoADatos
    {
        public List<Cadete> CargarCadetes(string rutaArchivo)
        {
            List<Cadete> listadoCadetes = new List<Cadete>();

            if (File.Exists(rutaArchivo))
            {
                string[] lineas = File.ReadAllLines(rutaArchivo);

                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split(',');

                    int id = int.Parse(datos[0]);
                    string nombre = datos[1];
                    string direccion = datos[2];
                    string telefono = datos[3];

                    listadoCadetes.Add(new Cadete(id, nombre, direccion, telefono));
                }
            }

            return listadoCadetes;
        }

        public List<Pedido> CargarPedidos(string rutaArchivo)
        {
            List<Pedido> listaPedidos = new List<Pedido>();

            if (File.Exists(rutaArchivo))
            {
                string[] lineas = File.ReadAllLines(rutaArchivo);

                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split(',');

                    int id = int.Parse(datos[0]);
                    string obs = datos[1];
                    string nombreCli = datos[2];
                    string telefono = datos[3];
                    string dirCli = datos[4];
                    string obsCli = datos[5];

                    listaPedidos.Add(new Pedido(id, obs, nombreCli, telefono, dirCli, obsCli));
                }
            }

            return listaPedidos;
        }
    }
}

