using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ComprarModelos3D
{
    // PageObject de la página Comprar modelos 3D (formulario de la compra)
    public class ComprarModelos3D_PO : PageObject
    {
        private By _tablaSeleccionados = By.Id("TablaModelosSeleccionados");
        private By _nombre = By.Id("NombreCliente");
        private By _apellidos = By.Id("ApellidosCliente");
        private By _direccion = By.Id("DireccionFacturacion");
        private By _metodoPago = By.Id("MetodoPago");
        private By _descripcion = By.Id("Descripcion");
        private By _precioTotal = By.Id("PrecioTotal");
        private By _errores = By.Id("ErroresCompra");
        private By _botonConfirmar = By.Id("confirmarYPagar");
        private By _botonModificar = By.Id("modificarModelos");

        public ComprarModelos3D_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        public void EsperarPagina()
        {
            WaitForBeingVisible(_botonConfirmar);
        }

        public void RellenarDatos(string nombre, string apellidos, string direccion, string metodoPago, string descripcion)
        {
            EsperarPagina();
            Escribir(_nombre, nombre);
            Escribir(_apellidos, apellidos);
            Escribir(_direccion, direccion);
            new SelectElement(_driver.FindElement(_metodoPago)).SelectByText(metodoPago);
            Escribir(_descripcion, descripcion);
        }

        public void EscribirNombre(string nombre)
        {
            EsperarPagina();
            Escribir(_nombre, nombre);
        }

        public void CambiarLicencias(string nombreModelo, int cantidad)
        {
            By input = By.XPath($"//table[@id='TablaModelosSeleccionados']//tr[td[normalize-space()='{nombreModelo}']]//input");
            WaitForBeingVisible(input);
            var elemento = _driver.FindElement(input);
            elemento.SendKeys(Keys.Control + "a");
            elemento.SendKeys(cantidad.ToString());
            elemento.SendKeys(Keys.Tab);
            Esperar();
        }

        public void PulsarConfirmar()
        {
            WaitForBeingClickable(_botonConfirmar);
            _driver.FindElement(_botonConfirmar).Click();
            Esperar();
        }

        public void PulsarModificar()
        {
            WaitForBeingClickable(_botonModificar);
            _driver.FindElement(_botonModificar).Click();
        }

        public bool CheckModelosSeleccionados(List<string[]> filasEsperadas)
        {
            return CheckBodyTable(filasEsperadas, _tablaSeleccionados);
        }

        public bool CheckError(string errorEsperado)
        {
            WaitForBeingVisible(_errores);
            return _driver.FindElement(_errores).Text.Contains(errorEsperado);
        }

        public bool CheckPrecioTotal(string precioEsperado)
        {
            WaitForBeingVisible(_precioTotal);
            return _driver.FindElement(_precioTotal).Text == precioEsperado;
        }

        public bool CheckSubtotal(string nombreModelo, string subtotalEsperado)
        {
            By celda = By.XPath($"//table[@id='TablaModelosSeleccionados']//tr[td[normalize-space()='{nombreModelo}']]/td[last()]");
            WaitForBeingVisible(celda);
            return _driver.FindElement(celda).Text == subtotalEsperado;
        }

        public bool CheckNombre(string nombreEsperado)
        {
            WaitForBeingVisible(_nombre);
            return _driver.FindElement(_nombre).GetDomProperty("value") == nombreEsperado;
        }

        private void Escribir(By campo, string texto)
        {
            var elemento = _driver.FindElement(campo);
            elemento.Clear();
            if (!string.IsNullOrEmpty(texto))
                elemento.SendKeys(texto);
        }

        private void Esperar() => System.Threading.Thread.Sleep(1000);
    }
}