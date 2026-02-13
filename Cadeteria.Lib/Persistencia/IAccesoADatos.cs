//para que quede mas ordenado, cada CLASS deberia tener su propio archivo
using Cadeteria.Lib.Modelos;

namespace Cadeteria.Lib.Persistencia
{
    public interface IAccesoADatos
    {
        List<Cadete> CargarCadetes(string rutaArchivo);
        List<Pedido> CargarPedidos(string rutaArchivo);
    }
}
