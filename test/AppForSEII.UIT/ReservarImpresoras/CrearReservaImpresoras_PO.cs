using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ReservarImpresoras
{
    // PageObject de la página Confirmar reserva de impresoras 3D
    public class CrearReservaImpresoras_PO : PageObject
    {
        private By _tablaSeleccionadas = By.Id("TablaImpresorasSeleccionadas");
        private By _precioTotal = By.Id("PrecioTotal");
        private By _nombre = By.Id("NombreCliente");
        private By _apellidos = By.Id("ApellidosCliente");
        private By _direccion = By.Id("DireccionFacturacion");
        private By _metodoPago = By.Id("MetodoPago");
        private By _carritoVacio = By.Id("CarritoVacio");
        private By _botonSeleccionar = By.Id("seleccionarImpresoras");
        private By _botonConfirmar = By.Id("confirmarReserva");
        private By _botonModificar = By.Id("modificarImpresoras");

        public CrearReservaImpresoras_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // Espera a que la página termine de cargar (con impresoras o con el carrito vacío)
        public void EsperarPagina()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(_botonConfirmar).Count > 0
                || d.FindElements(_carritoVacio).Count > 0);
        }

        public void RellenarDatos(string nombre, string apellidos, string direccion, string metodoPago)
        {
            EsperarPagina();
            Escribir(_nombre, nombre);
            Escribir(_apellidos, apellidos);
            Escribir(_direccion, direccion);
            new SelectElement(_driver.FindElement(_metodoPago)).SelectByText(metodoPago);
        }

        public void EscribirNombre(string nombre)
        {
            EsperarPagina();
            Escribir(_nombre, nombre);
        }

        // tiempo: el texto que se ve en el desplegable ("1 hora", "2 horas", ..., "1 día", "2 días")
        public void CambiarTiempoReserva(string nombreImpresora, string tiempo)
        {
            By select = By.XPath($"//table[@id='TablaImpresorasSeleccionadas']//tr[td[normalize-space()='{nombreImpresora}']]//select");
            WaitForBeingVisible(select);
            new SelectElement(_driver.FindElement(select)).SelectByText(tiempo);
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

        public void PulsarSeleccionarImpresoras()
        {
            // Blazor puede repintar el botón mientras se pulsa: se reintenta si el elemento queda obsoleto
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d =>
            {
                try
                {
                    var boton = d.FindElement(_botonSeleccionar);
                    if (!boton.Displayed || !boton.Enabled)
                        return false;
                    boton.Click();
                    return true;
                }
                catch (Exception e) when (e is NoSuchElementException || e is StaleElementReferenceException)
                {
                    return false;
                }
            });
        }

        // Cada fila: nombre, modelo, tipo (y opcionalmente el resto de columnas que no cambian)
        public bool CheckImpresorasSeleccionadas(List<string[]> filasEsperadas)
        {
            return CheckBodyTable(filasEsperadas, _tablaSeleccionadas);
        }

        // El error puede mostrarse en la lista de errores de la reserva o en un mensaje de validación del formulario
        public bool CheckError(string errorEsperado)
        {
            try
            {
                new WebDriverWait(_driver, TimeSpan.FromSeconds(15))
                    .Until(d => d.FindElement(By.TagName("body")).Text.Contains(errorEsperado));
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                _output.WriteLine($"Error no encontrado: '{errorEsperado}'. Texto de la página:\n{_driver.FindElement(By.TagName("body")).Text}");
                return false;
            }
        }

        public bool CheckCarritoVacio()
        {
            WaitForBeingVisible(_carritoVacio);
            return _driver.FindElement(_carritoVacio).Displayed;
        }

        public bool CheckPrecioTotal(string precioEsperado)
        {
            WaitForBeingVisible(_precioTotal);
            return _driver.FindElement(_precioTotal).Text == precioEsperado;
        }

        public bool CheckSubtotal(string nombreImpresora, string subtotalEsperado)
        {
            By celda = By.XPath($"//table[@id='TablaImpresorasSeleccionadas']//tr[td[normalize-space()='{nombreImpresora}']]/td[last()]");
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

        // Blazor necesita un momento para volver a pintar la página tras cada acción
        private void Esperar() => System.Threading.Thread.Sleep(1000);
    }
}
