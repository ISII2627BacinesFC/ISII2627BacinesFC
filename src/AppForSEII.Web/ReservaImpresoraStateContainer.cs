using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class ReservaImpresoraStateContainer
    {
        public ReservaImpresoraDetalleDTO Reserva { get; private set; } = NuevaReserva();

        private static ReservaImpresoraDetalleDTO NuevaReserva()
        {
            return new ReservaImpresoraDetalleDTO()
            {
                NombreCliente = string.Empty,
                ApellidosCliente = string.Empty,
                DireccionFacturacion = string.Empty,
                MetodoPago = MetodoPago.TarjetaCredito,
                Lineas = new List<LineaReservaImpresoraDTO>()
            };
        }

        public void AddImpresoraToReserva(ImpresoraParaReservaDTO impresora)
        {
            if (!Reserva.Lineas.Any(l => l.ImpresoraId == impresora.Id))
            {
                Reserva.Lineas.Add(new LineaReservaImpresoraDTO()
                {
                    ImpresoraId = impresora.Id,
                    Nombre = impresora.Nombre,
                    Modelo = impresora.Modelo,
                    Tipo = impresora.Tipo,
                    Descripcion = impresora.Descripcion,
                    PrecioKilovatioHora = impresora.PrecioKilovatioHora,
                    PrecioReserva = impresora.PrecioReserva,
                    // Por defecto, cada impresora se reserva durante una hora (paso 3)
                    TiempoReserva = TiempoReserva.UnaHora,
                    PrecioSubtotal = impresora.PrecioReserva
                });
            }
            ComputeTotalPrice();
        }

        public void RemoveLineaFromReserva(LineaReservaImpresoraDTO linea)
        {
            Reserva.Lineas.Remove(linea);
            ComputeTotalPrice();
        }

        public void UpdateTiempoReserva(LineaReservaImpresoraDTO linea, TiempoReserva tiempo)
        {
            linea.TiempoReserva = tiempo;
            linea.PrecioSubtotal = ObtenerHoras(tiempo) * linea.PrecioReserva;
            ComputeTotalPrice();
        }

        public void ComputeTotalPrice()
        {
            foreach (var linea in Reserva.Lineas)
                linea.PrecioSubtotal = ObtenerHoras(linea.TiempoReserva) * linea.PrecioReserva;

            Reserva.PrecioTotal = Reserva.Lineas.Sum(l => l.PrecioSubtotal);
        }

        public void ClearReserva()
        {
            Reserva = NuevaReserva();
        }

        public static int ObtenerHoras(TiempoReserva tiempo) => tiempo switch
        {
            TiempoReserva.UnaHora => 1,
            TiempoReserva.DosHoras => 2,
            TiempoReserva.TresHoras => 3,
            TiempoReserva.CuatroHoras => 4,
            TiempoReserva.CincoHoras => 5,
            TiempoReserva.UnDia => 24,
            TiempoReserva.DosDias => 48,
            _ => 0
        };
    }
}
