using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ComprarAccesorios
{
    // PageObject de la página Finalizar compra de accesorios (datos de la compra)
    public class CrearCompraAccesorios_PO : PageObject
    {
        private By _tablaSeleccionados = By.Id("TablaAccesoriosSeleccionados");
        private By _nombre = By.Id("NombreCliente");
        private By _apellidos = By.Id("ApellidosCliente");
        private By _direccion = By.Id("DireccionEnvio");
        private By _telefono = By.Id("NumeroTelefono");
        private By _metodoPago = By.Id("MetodoPago");
        private By _precioTotal = By.Id("PrecioTotal");
        private By _errores = By.Id("ErroresCompra");
        private By _botonConfirmar = By.Id("confirmarYPagar");
        private By _botonModificar = By.Id("modificarAccesorios");

        public CrearCompraAccesorios_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        public void EsperarPagina()
        {
            WaitForBeingVisible(_botonConfirmar);
        }

        // metodoPago: el texto del desplegable ("Tarjeta de crédito", "PayPal" o "Bizum")
        public void RellenarDatos(string nombre, string apellidos, string direccion, string telefono, string metodoPago)
        {
            EsperarPagina();
            Escribir(_nombre, nombre);
            Escribir(_apellidos, apellidos);
            Escribir(_direccion, direccion);
            Escribir(_telefono, telefono);
            new SelectElement(_driver.FindElement(_metodoPago)).SelectByText(metodoPago);
        }

        public void EscribirNombre(string nombre)
        {
            EsperarPagina();
            Escribir(_nombre, nombre);
        }

        // FA 5: cambia las unidades de un accesorio ya seleccionado
        public void CambiarCantidad(string nombreAccesorio, int cantidad)
        {
            By input = By.XPath($"//table[@id='TablaAccesoriosSeleccionados']//tr[td[normalize-space()='{nombreAccesorio}']]//input");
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

        // Cada fila: nombre, categoría, compatibilidad, precio por unidad
        public bool CheckAccesoriosSeleccionados(List<string[]> filasEsperadas)
        {
            return CheckBodyTable(filasEsperadas, _tablaSeleccionados);
        }

        public bool CheckError(string errorEsperado)
        {
            WaitForBeingVisible(_errores);
            var erroresActuales = _driver.FindElement(_errores).Text;
            if (!erroresActuales.Contains(errorEsperado))
                _output.WriteLine($"Error: esperado '{errorEsperado}', actual '{erroresActuales}'");
            return erroresActuales.Contains(errorEsperado);
        }

        public bool CheckPrecioTotal(string precioEsperado)
        {
            WaitForBeingVisible(_precioTotal);
            return _driver.FindElement(_precioTotal).Text == precioEsperado;
        }

        public bool CheckSubtotal(string nombreAccesorio, string subtotalEsperado)
        {
            By celda = By.XPath($"//table[@id='TablaAccesoriosSeleccionados']//tr[td[normalize-space()='{nombreAccesorio}']]/td[last()]");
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
