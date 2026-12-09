using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class CompraModelo3DStateContainer
    {
        public CompraModelo3DDetalleDTO Compra { get; private set; } = NuevaCompra();

        private static CompraModelo3DDetalleDTO NuevaCompra()
        {
            return new CompraModelo3DDetalleDTO()
            {
                NombreCliente = string.Empty,
                ApellidosCliente = string.Empty,
                CorreoElectronico = string.Empty,
                DireccionFacturacion = string.Empty,
                MetodoPago = MetodoPago.TarjetaCredito,
                Lineas = new List<LineaCompraModeloDTO>()
            };
        }

        public void AddModeloToCompra(Modelo3DParaComprarDTO modelo)
        {
            if (!Compra.Lineas.Any(l => l.ModeloId == modelo.Id))
            {
                Compra.Lineas.Add(new LineaCompraModeloDTO()
                {
                    ModeloId = modelo.Id,
                    Nombre = modelo.Nombre,
                    Categoria = modelo.Categoria,
                    Formato = modelo.Formato,
                    Licencia = modelo.Licencia,
                    CantidadLicencias = 1,
                    PrecioUnidad = modelo.Precio
                });
            }
            ComputeTotalPrice();
        }

        public void RemoveLineaFromCompra(LineaCompraModeloDTO linea)
        {
            Compra.Lineas.Remove(linea);
            ComputeTotalPrice();
        }

        public void ComputeTotalPrice()
        {
            foreach (var linea in Compra.Lineas)
                linea.Subtotal = linea.PrecioUnidad * linea.CantidadLicencias;

            Compra.PrecioTotal = Compra.Lineas.Sum(l => l.Subtotal);
        }

        public void ClearCompra()
        {
            Compra = NuevaCompra();
        }
    }
}