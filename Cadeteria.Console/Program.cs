using Cadeteria.Lib.Modelos;
using Cadeteria.Lib.Persistencia;

Console.WriteLine("Seleccione fuente de datos:");
Console.WriteLine("1 - CSV");
Console.WriteLine("2 - JSON");

string opcion = Console.ReadLine();

IAccesoADatos acceso;
string rutaCadetes, rutaPedidos;

if (opcion == "1"){
    acceso = new AccesoADatosCSV();
    rutaCadetes = "src/cadetes.csv";
    rutaPedidos = "src/pedidos.csv";
}else{
    acceso = new AccesoADatosJSON();
    rutaCadetes = "src/cadetes.json";
    rutaPedidos = "src/pedidos.json";
}

var cadeteria = new Cadeteria.Lib.Modelos.Cadeteria("Flash Express", "381-123456");

// Cadeteria cadeteria = new Cadeteria("Flash Express", "381-123456");

cadeteria.ListadoCadetes = acceso.CargarCadetes(rutaCadetes);
cadeteria.ListadoPedidos = acceso.CargarPedidos(rutaPedidos);

if(cadeteria.ListadoCadetes.Count == 0) Console.WriteLine("vaciio");
if(cadeteria.ListadoPedidos.Count == 0) Console.WriteLine("vacioo");

Console.WriteLine("=== CADETES ===");
foreach (var c in cadeteria.ObtenerCadetes()){
    Console.WriteLine(c);
}

Console.WriteLine("=== PEDIDOS ===");
foreach (var p in cadeteria.ObtenerPedidos()){
    Console.WriteLine(p);
}
