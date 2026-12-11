using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ComprarAccesorios
{
    // PageObject de la página Detalle de la compra de accesorios
    public class DetalleCompraAccesorios_PO : PageObject
    {
        private By _compraRealizada = By.Id("CompraRealizada");
        private By _tablaComprados = By.Id("TablaAccesoriosComprados");

        public DetalleCompraAccesorios_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        public bool CheckCompraRealizada()
        {
            WaitForBeingVisible(_compraRealizada);
            return _driver.FindElement(_compraRealizada).Displayed;
        }

        // idCampo: NombreApellidos, DireccionEnvio, NumeroTelefono, MetodoPago o PrecioTotal
        public bool CheckDato(string idCampo, string valorEsperado)
        {
            By campo = By.Id(idCampo);
            WaitForBeingVisible(campo);
            var valorActual = _driver.FindElement(campo).Text;
            if (valorActual != valorEsperado)
                _output.WriteLine($"Error en {idCampo}: esperado '{valorEsperado}', actual '{valorActual}'");
            return valorActual == valorEsperado;
        }

        // Cada fila: nombre, categoría, compatibilidad, cantidad, precio por unidad, subtotal
        public bool CheckAccesoriosComprados(List<string[]> filasEsperadas)
        {
            return CheckBodyTable(filasEsperadas, _tablaComprados);
        }
    }
}
