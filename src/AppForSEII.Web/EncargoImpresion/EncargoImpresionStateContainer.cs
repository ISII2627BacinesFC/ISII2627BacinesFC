using AppForSEII.Web.API;
namespace AppForSEII.Web.EncargoImpresion
// Para Blazor:
{
    public class EncargoImpresionStateContainer
    {
        public EncargoImpresionCreateDTO Encargo { get; private set; } = new EncargoImpresionCreateDTO()
        {
            MetodoPago = MetodoPago.TarjetaCredito.ToString(),
            Lineas = new List<LineaEncargoImpresionCreateDTO>()
        };

        //Lista uxiliar para almacenar los dato de cada pieza del carrito: (parte del Select y post)
        public IList<Pieza3DForEncargoDTO> PiezasSeleccionadas { get; private set; } = new List<Pieza3DForEncargoDTO>();

        public double PrecioTotalAproximado => PiezasSeleccionadas.Sum(p =>
        {
            var linea = Encargo.Lineas.FirstOrDefault(l => l.PiezaId == p.Id);
            int cantidad = linea?.Cantidad ?? 1;
            return p.PrecioAproximado * cantidad;
        });
        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();

        public void AddPiezaToEncargo(Pieza3DForEncargoDTO pieza)
        {
            if (!PiezasSeleccionadas.Any(p => p.Id == pieza.Id))
            {
                int materialIdPorDefecto = pieza.MaterialPorDefecto switch
                {
                    "PLA" => 1,
                    "Resina Blanca" => 2,
                    "PETG" => 3,
                    _ => 1
                };
                PiezasSeleccionadas.Add(pieza);
                Encargo.Lineas.Add(new LineaEncargoImpresionCreateDTO
                {
                    PiezaId = pieza.Id,
                    MaterialId = materialIdPorDefecto,
                    Cantidad = 1
                });
                NotifyStateChanged();
            }
        }

        public void RemovePiezaFromEncargo(Pieza3DForEncargoDTO pieza)
        {
            var piezaEnLista = PiezasSeleccionadas.FirstOrDefault(p => p.Id == pieza.Id);
            if (piezaEnLista != null)
            {
                PiezasSeleccionadas.Remove(piezaEnLista);
            }

            var linea = Encargo.Lineas.FirstOrDefault(l => l.PiezaId == pieza.Id);
            if (linea != null)
            {
                Encargo.Lineas.Remove(linea);
            }
            NotifyStateChanged();
        }

        public void ClearCarrito()
        {
            PiezasSeleccionadas.Clear();
            Encargo.Lineas.Clear();
            NotifyStateChanged();
        }

        public void EncargoProcessed()
        {
            Encargo = new EncargoImpresionCreateDTO()
            {
                MetodoPago = MetodoPago.TarjetaCredito.ToString(),
                Lineas = new List<LineaEncargoImpresionCreateDTO>()
            };
            PiezasSeleccionadas.Clear();
            NotifyStateChanged();
        }
    }
}