using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ReservarImpresoras
{
    // PageObject de la página Confirmar reserva de impresoras 3D
    public class CrearReservaImpresoras_PO : PageObject
    {
        private By _tablaSeleccionadas = By.Id("TablaImpresorasSeleccionadas");
        private By _precioTotal = By.Id("PrecioTotal");
        private By _botonConfirmar = By.Id("confirmarReserva");

        public CrearReservaImpresoras_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        public void EsperarPagina()
        {
            WaitForBeingVisible(_botonConfirmar);
        }

        // Cada fila: nombre, modelo, tipo (y opcionalmente el resto de columnas que no cambian)
        public bool CheckImpresorasSeleccionadas(List<string[]> filasEsperadas)
        {
            return CheckBodyTable(filasEsperadas, _tablaSeleccionadas);
        }

        public bool CheckPrecioTotal(string precioEsperado)
        {
            WaitForBeingVisible(_precioTotal);
            return _driver.FindElement(_precioTotal).Text == precioEsperado;
        }
    }
}
