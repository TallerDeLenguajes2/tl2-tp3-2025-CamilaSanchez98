namespace Cadeteria.Lib.Modelos
{
    
    public enum EstadoPedido { Pendiente, Entregado, Cancelado, NoDefinido }

    public class Pedido
    {
        public int Nro { get; set; }
        public string Obs { get; set; }
        public EstadoPedido Estado { get; set; }
        public Cliente Cliente { get; set; }
        public Cadete Cadete {get;set;}

        public Pedido()
        {
            //JSON necesita el constructor vacío
        }
        public Pedido(int nro, string obs, string nombreCli, string telCli, string dirCli, string refCli)
        {
            Nro = nro;
            Obs = obs;
            Estado = EstadoPedido.Pendiente;
            Cliente = new Cliente(nombreCli, dirCli, telCli, refCli);
            Cadete = null;
        }

        public void CambiarEstado(EstadoPedido nuevoEstado)
        {
            Estado = nuevoEstado;
        }
        public override string ToString()
        {
            string nombreCadete = (Cadete != null) ? Cadete.Nombre : "Sin Asignar";
            
            return $"Pedido #{Nro} | Obs: {Obs} | Cliente: {Cliente.Nombre} | Estado: {Estado} | Cadete: {nombreCadete}";
        }
    }
}