using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    // Textos que se muestran al cliente para los datos del caso de uso Comprar accesorios
    public static class AccesoriosFormato
    {
        public static string NombreCategoria(CategoriaAccesorio categoria)
        {
            return categoria switch
            {
                CategoriaAccesorio.Boquillas => "Boquillas",
                CategoriaAccesorio.BasesDeImpresion => "Bases de impresión",
                CategoriaAccesorio.Herramientas => "Herramientas",
                CategoriaAccesorio.KitsDeLimpieza => "Kits de limpieza",
                CategoriaAccesorio.Repuestos => "Repuestos",
                _ => categoria.ToString()
            };
        }

        public static string NombreMetodoPago(MetodoPago metodoPago)
        {
            return metodoPago switch
            {
                MetodoPago.TarjetaCredito => "Tarjeta de crédito",
                MetodoPago.PayPal => "PayPal",
                MetodoPago.Bizum => "Bizum",
                _ => metodoPago.ToString()
            };
        }

        public static string FormatoPrecio(double precio)
        {
            return precio.ToString("0.00") + " €";
        }
    }
}
