using AppForSEII.UIT.Shared;
using System.Text.RegularExpressions;

namespace AppForSEII.UIT.ReservarImpresoras
{
    // PageObject de la página Detalle de la reserva de impresoras 3D
    public class DetalleReservaImpresoras_PO : PageObject
    {
        private By _reservaRealizada = By.Id("ReservaRealizada");
        private By _errorReserva = By.Id("ErrorReserva");
        private By _tablaReservadas = By.Id("TablaImpresorasReservadas");
        private By _precioTotalTabla = By.Id("PrecioTotalTabla");
        private By _botonVolver = By.Id("VolverASeleccion");

        public DetalleReservaImpresoras_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        public void EsperarPagina()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(_reservaRealizada).Count > 0
                || d.FindElements(_errorReserva).Count > 0);
        }

        public bool CheckReservaRealizada()
        {
            WaitForBeingVisible(_reservaRealizada);
            return _driver.FindElement(_reservaRealizada).Displayed;
        }

        public bool CheckError(string errorEsperado)
        {
            WaitForBeingVisible(_errorReserva);
            var textoActual = _driver.FindElement(_errorReserva).Text;
            if (!textoActual.Contains(errorEsperado))
                _output.WriteLine($"Error: esperado '{errorEsperado}', actual '{textoActual}'");
            return textoActual.Contains(errorEsperado);
        }

        // idCampo: NombreApellidos, DireccionFacturacion, FechaReserva, MetodoPago o PrecioTotal
        public bool CheckDato(string idCampo, string valorEsperado)
        {
            By campo = By.Id(idCampo);
            WaitForBeingVisible(campo);
            var valorActual = _driver.FindElement(campo).Text;
            if (valorActual != valorEsperado)
                _output.WriteLine($"Error en {idCampo}: esperado '{valorEsperado}', actual '{valorActual}'");
            return valorActual == valorEsperado;
        }

        // La fecha de reserva se genera al crear la reserva: solo se comprueba su formato
        public bool CheckFechaReserva()
        {
            By campo = By.Id("FechaReserva");
            WaitForBeingVisible(campo);
            var valorActual = _driver.FindElement(campo).Text.Trim();
            return Regex.IsMatch(valorActual, @"^\d{2}/\d{2}/\d{4} \d{2}:\d{2}$");
        }

        // Cada fila: nombre, modelo, tipo (y opcionalmente el resto de columnas que no cambian)
        public bool CheckLineasReservadas(List<string[]> filasEsperadas)
        {
            return CheckBodyTable(filasEsperadas, _tablaReservadas);
        }

        public bool CheckPrecioTotalTabla(string precioEsperado)
        {
            WaitForBeingVisible(_precioTotalTabla);
            return _driver.FindElement(_precioTotalTabla).Text == precioEsperado;
        }

        public void PulsarVolver()
        {
            WaitForBeingClickable(_botonVolver);
            _driver.FindElement(_botonVolver).Click();
        }
    }
}
