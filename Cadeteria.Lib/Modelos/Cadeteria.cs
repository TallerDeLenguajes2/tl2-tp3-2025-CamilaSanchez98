using System.Linq;

namespace Cadeteria.Lib.Modelos
{
    public class Cadeteria
    {
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public List<Cadete> ListadoCadetes { get; set; }
        public List<Pedido> ListadoPedidos { get; set; }

        public Cadeteria(string nombre, string telefono)
        {
            Nombre = nombre;
            Telefono = telefono;
            ListadoCadetes = new List<Cadete>();
            ListadoPedidos = new List<Pedido>();
        }

        public Pedido BuscarPedido(int nroPedido)
        {
            return ListadoPedidos.FirstOrDefault(p => p.Nro == nroPedido);
        }

        public List<string> ObtenerCadetes()
        {
            return ListadoCadetes
                    .OrderBy(c => c.Id)
                    .Select(c => c.ToString())
                    .ToList();
        }

        public List<string> ObtenerPedidos()
        {
            return ListadoPedidos
                    .OrderBy(p => p.Nro)
                    .Select(p => p.ToString())
                    .ToList();
        }

        public List<string> ObtenerPedidosPendientes()
        {
            return ListadoPedidos
                    .Where(p => p.Estado == EstadoPedido.Pendiente) // devuelve un IEnumerable<Pedido>
                    .OrderBy(p => p.Nro) //orden ascendente
                    .Select(p => $"#{p.Nro} - Cliente: {p.Cliente.Nombre}") // transforma un PEDIDO en un STRING, devuelve un IEnumerable<string>
                    .ToList(); //convierte a List<string>
        }

        public void AgregarPedido(int nro, string obs, string nombreCli, string telCli, string dirCli, string refCli)
        {
            Pedido nuevo = new Pedido(nro, obs, nombreCli, telCli, dirCli, refCli);
            ListadoPedidos.Add(nuevo);
        }

        public bool AsignarPedido(int idPedido, int idCadete)
        {
            Pedido pedido = BuscarPedido(idPedido);
            Cadete cadete = ListadoCadetes.FirstOrDefault(c => c.Id == idCadete);

            if (pedido != null && cadete != null)
            {
                pedido.Cadete = cadete;
                return true;
            }
            return false;
        }

        public float JornalACobrar(int idCadete)
        {
            int entregados = ListadoPedidos.Count(p =>
                                                    p.Cadete != null &&
                                                    p.Cadete.Id == idCadete &&
                                                    p.Estado == EstadoPedido.Entregado);

            return entregados * 500;
        }

        public int BorrarPedidosEntregados()
        {
            return ListadoPedidos.RemoveAll(p => p.Estado == EstadoPedido.Entregado);
        }
    }
}
/*OTROS METODOS UTILES DE LINQ:

    1) ANY: devuelve TRUE o FALSE si hay alguno que cumpla la condicion dada
    bool hayPendientes = ListadoPedidos.Any(p => p.Estado == EstadoPedido.Pendiente);

    2)COUNT: cuenta todos los elementos o le paso alguna condicion
    int pendientes = ListadoPedidos.Count(p => p.Estado == EstadoPedido.Pendiente);

    3)SUM: suma todos los valores dados
    int total = ListadoPedidos.Sum(p => p.Nro);

*/
