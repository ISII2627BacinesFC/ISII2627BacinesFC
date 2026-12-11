using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    // Guarda la compra de accesorios mientras el cliente pasa de una página a otra
    // (seleccionar accesorios -> datos de la compra), sin perder lo que ya ha elegido.
    public class CompraAccesoriosStateContainer
    {
        public CompraAccesoriosParaCrearDTO Compra { get; private set; } = NuevaCompra();

        // Stock disponible de cada accesorio del carrito (clave: id del accesorio).
        // Se usa para avisar de la cantidad máxima disponible (FA 3.1 y FA 5).
        public Dictionary<int, int> StockDisponible { get; private set; } = new Dictionary<int, int>();

        private static CompraAccesoriosParaCrearDTO NuevaCompra()
        {
            return new CompraAccesoriosParaCrearDTO()
            {
                UserNameCliente = string.Empty,
                NombreCliente = string.Empty,
                ApellidosCliente = string.Empty,
                DireccionEnvio = string.Empty,
                NumeroTelefono = string.Empty,
                MetodoPago = MetodoPago.TarjetaCredito,
                Lineas = new List<LineaCompraAccesorioDTO>()
            };
        }

        // Añade el accesorio al carrito (paso 3). Si ya estaba, suma las unidades.
        // Devuelve un mensaje de error si la cantidad no es válida, o null si se ha añadido.
        public string? AddAccesorioToCompra(Accesorio3DParaComprarDTO accesorio, int cantidad)
        {
            if (cantidad < 1)
                return $"Error! La cantidad de {accesorio.Nombre} debe ser al menos 1.";

            var linea = Compra.Lineas.FirstOrDefault(l => l.AccesorioId == accesorio.Id);
            int cantidadTotal = (linea?.Cantidad ?? 0) + cantidad;

            // FA 3.1: no se puede pedir más de lo que hay en stock
            if (cantidadTotal > accesorio.CantidadDisponible)
                return MensajeStockMaximo(accesorio.Nombre, accesorio.CantidadDisponible);

            if (linea == null)
            {
                Compra.Lineas.Add(new LineaCompraAccesorioDTO()
                {
                    AccesorioId = accesorio.Id,
                    Nombre = accesorio.Nombre,
                    Categoria = accesorio.Categoria,
                    Compatibilidad = accesorio.Compatibilidad,
                    Cantidad = cantidad,
                    PrecioUnidad = accesorio.Precio
                });
            }
            else
            {
                linea.Cantidad = cantidadTotal;
            }

            StockDisponible[accesorio.Id] = accesorio.CantidadDisponible;
            ComputeTotalPrice();
            return null;
        }

        public void RemoveLineaFromCompra(LineaCompraAccesorioDTO linea)
        {
            Compra.Lineas.Remove(linea);
            StockDisponible.Remove(linea.AccesorioId);
            ComputeTotalPrice();
        }

        // Comprueba las unidades de cada línea (FA 3.1 y FA 5).
        // Devuelve la lista de errores; vacía si todas las cantidades son correctas.
        public List<string> ComprobarCantidades()
        {
            var errores = new List<string>();
            foreach (var linea in Compra.Lineas)
            {
                if (linea.Cantidad < 1)
                    errores.Add($"Error! La cantidad de {linea.Nombre} debe ser al menos 1.");
                else if (StockDisponible.TryGetValue(linea.AccesorioId, out int stock) && linea.Cantidad > stock)
                    errores.Add(MensajeStockMaximo(linea.Nombre, stock));
            }
            return errores;
        }

        // Actualiza el subtotal de cada línea y el precio total de la compra
        public void ComputeTotalPrice()
        {
            foreach (var linea in Compra.Lineas)
                linea.Subtotal = linea.PrecioUnidad * linea.Cantidad;

            Compra.PrecioTotal = Compra.Lineas.Sum(l => l.Subtotal);
        }

        public void ClearCompra()
        {
            Compra = NuevaCompra();
            StockDisponible = new Dictionary<int, int>();
        }

        private static string MensajeStockMaximo(string nombreAccesorio, int stock)
        {
            return $"Error! Solo hay {stock} unidades disponibles de {nombreAccesorio}.";
        }
    }
}
