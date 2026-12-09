using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ComprarModelos3D
{
    // PageObject de la página Detalle de la compra de modelos 3D
    public class DetalleCompraModelos3D_PO : PageObject
    {
        private By _compraRealizada = By.Id("CompraRealizada");
        private By _tablaComprados = By.Id("TablaModelosComprados");
        private By _avisosLicencia = By.XPath("//div[starts-with(@id,'AvisoLicencia_')]");

        public DetalleCompraModelos3D_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        public bool CheckCompraRealizada()
        {
            WaitForBeingVisible(_compraRealizada);
            return _driver.FindElement(_compraRealizada).Displayed;
        }

        // idCampo: NombreApellidos, CorreoElectronico, DireccionFacturacion, MetodoPago, Descripcion o PrecioTotal
        public bool CheckDato(string idCampo, string valorEsperado)
        {
            By campo = By.Id(idCampo);
            WaitForBeingVisible(campo);
            var valorActual = _driver.FindElement(campo).Text;
            if (valorActual != valorEsperado)
                _output.WriteLine($"Error en {idCampo}: esperado '{valorEsperado}', actual '{valorActual}'");
            return valorActual == valorEsperado;
        }

        public bool CheckModelosComprados(List<string[]> filasEsperadas)
        {
            return CheckBodyTable(filasEsperadas, _tablaComprados);
        }

        public bool CheckAvisoLicencia(string nombreModelo, string nombreLicencia)
        {
            WaitForBeingVisible(_avisosLicencia);
            return _driver.FindElements(_avisosLicencia)
                .Any(a => a.Text.Contains(nombreModelo) && a.Text.Contains(nombreLicencia));
        }

        public int NumeroAvisosLicencia()
        {
            WaitForBeingVisible(_compraRealizada);
            return _driver.FindElements(_avisosLicencia).Count;
        }
    }
}