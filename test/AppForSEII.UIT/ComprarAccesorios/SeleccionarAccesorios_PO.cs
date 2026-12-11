using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ComprarAccesorios
{
    // PageObject de la página Seleccionar accesorios para comprar
    public class SeleccionarAccesorios_PO : PageObject
    {
        private By _filtroNombre = By.Id("filtroNombre");
        private By _filtroCategoria = By.Id("filtroCategoria");
        private By _botonBuscar = By.Id("buscarAccesorios");
        private By _tablaAccesorios = By.Id("TablaAccesorios");
        private By _noHayAccesorios = By.Id("NoHayAccesorios");
        private By _errorCantidad = By.Id("ErrorCantidad");
        private By _carritoVacio = By.Id("CarritoVacio");
        private By _precioTotal = By.Id("PrecioTotal");
        private By _botonFinalizar = By.Id("finalizarCompra");

        public SeleccionarAccesorios_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // Espera a que la página haya terminado de cargar la lista de accesorios
        // (al cargar, Blazor vuelve a pintar la página y los elementos anteriores dejan de ser válidos)
        public void EsperarPagina()
        {
            WaitForBeingVisible(_botonFinalizar);
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(_tablaAccesorios).Count > 0
                || d.FindElements(_noHayAccesorios).Count > 0
                || d.FindElements(By.Id("ErrorAPI")).Count > 0);
            Esperar();
        }

        // categoria: el texto que se ve en el desplegable ("Bases de impresión", "Kits de limpieza"...) o "" para todas
        public void FiltrarAccesorios(string nombre, string categoria)
        {
            WaitForBeingVisible(_filtroNombre);
            var inputNombre = _driver.FindElement(_filtroNombre);
            inputNombre.Clear();
            if (!string.IsNullOrEmpty(nombre))
                inputNombre.SendKeys(nombre);

            var selectCategoria = new SelectElement(_driver.FindElement(_filtroCategoria));
            if (string.IsNullOrEmpty(categoria))
                selectCategoria.SelectByValue("");
            else
                selectCategoria.SelectByText(categoria);

            _driver.FindElement(_botonBuscar).Click();
            Esperar();
        }

        // Escribe la cantidad al lado del accesorio y pulsa Añadir (paso 3)
        public void AnadirAccesorio(string nombreAccesorio, int cantidad)
        {
            By fila = By.XPath($"//table[@id='TablaAccesorios']//tr[td[normalize-space()='{nombreAccesorio}']]");

            // Si Blazor vuelve a pintar la tabla mientras escribimos, buscamos la fila otra vez
            for (int intento = 1; ; intento++)
            {
                try
                {
                    WaitForBeingVisible(fila);
                    var inputCantidad = _driver.FindElement(fila).FindElement(By.TagName("input"));
                    inputCantidad.SendKeys(Keys.Control + "a");
                    inputCantidad.SendKeys(cantidad.ToString());
                    inputCantidad.SendKeys(Keys.Tab);
                    Esperar();

                    _driver.FindElement(fila).FindElement(By.TagName("button")).Click();
                    break;
                }
                catch (StaleElementReferenceException) when (intento < 3)
                {
                    Esperar();
                }
            }
            Esperar();
        }

        public void QuitarAccesorio(string nombreAccesorio)
        {
            By boton = By.XPath($"//ul[@id='CarritoAccesorios']//li[contains(normalize-space(.),'{nombreAccesorio}')]//button");
            WaitForBeingClickable(boton);
            _driver.FindElement(boton).Click();
            Esperar();
        }

        public void PulsarFinalizarCompra()
        {
            WaitForBeingClickable(_botonFinalizar);
            _driver.FindElement(_botonFinalizar).Click();
        }

        // Cada fila: nombre, categoría, compatibilidad (las columnas que no cambian al comprar)
        public bool CheckListaAccesorios(List<string[]> filasEsperadas)
        {
            return CheckBodyTable(filasEsperadas, _tablaAccesorios);
        }

        public bool CheckNoHayAccesorios(string mensajeEsperado)
        {
            WaitForBeingVisible(_noHayAccesorios);
            return _driver.FindElement(_noHayAccesorios).Text.Contains(mensajeEsperado);
        }

        public bool CheckErrorCantidad(string mensajeEsperado)
        {
            WaitForBeingVisible(_errorCantidad);
            var mensajeActual = _driver.FindElement(_errorCantidad).Text;
            if (!mensajeActual.Contains(mensajeEsperado))
                _output.WriteLine($"Error: esperado '{mensajeEsperado}', actual '{mensajeActual}'");
            return mensajeActual.Contains(mensajeEsperado);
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

        public bool BotonFinalizarHabilitado()
        {
            WaitForBeingVisible(_botonFinalizar);
            return _driver.FindElement(_botonFinalizar).Enabled;
        }

        // Blazor necesita un momento para volver a pintar la página tras cada acción
        private void Esperar() => System.Threading.Thread.Sleep(1000);
    }
}
