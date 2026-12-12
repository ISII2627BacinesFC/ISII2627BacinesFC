using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ReservarImpresoras
{
    // PageObject de la página Seleccionar impresoras 3D para reservar
    public class SeleccionarImpresoras_PO : PageObject
    {
        private By _filtroNombre = By.Id("filtroNombre");
        private By _filtroTipo = By.Id("filtroTipo");
        private By _botonBuscar = By.Id("buscarImpresoras");
        private By _tablaImpresoras = By.Id("TablaImpresoras");
        private By _noHayImpresoras = By.Id("NoHayImpresoras");
        private By _carrito = By.Id("CarritoImpresoras");
        private By _carritoVacio = By.Id("CarritoVacio");
        private By _precioTotal = By.Id("PrecioTotal");
        private By _botonReservar = By.Id("reservarImpresoras");

        public SeleccionarImpresoras_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // Espera a que la página haya terminado de cargar la lista de impresoras
        // (al cargar, Blazor vuelve a pintar la página y los elementos anteriores dejan de ser válidos)
        public void EsperarPagina()
        {
            WaitForBeingVisible(_botonReservar);
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(_tablaImpresoras).Count > 0
                || d.FindElements(_noHayImpresoras).Count > 0
                || d.FindElements(By.Id("ErrorAPI")).Count > 0);

            // En el arranque en frío la primera llamada a la API puede quedarse en el aviso de error:
            // si no hay tabla, se reintenta la búsqueda una vez antes de continuar.
            if (_driver.FindElements(_tablaImpresoras).Count == 0)
            {
                System.Threading.Thread.Sleep(1000);
                _driver.FindElement(_botonBuscar).Click();
                wait.Until(d => d.FindElements(_tablaImpresoras).Count > 0);
            }

            Esperar();
        }

        // tipo: el texto que se ve en el desplegable ("Filamento", "Resina", "Polimero") o "" para todos
        public void FiltrarImpresoras(string nombre, string tipo)
        {
            WaitForBeingVisible(_filtroNombre);
            var inputNombre = _driver.FindElement(_filtroNombre);
            inputNombre.Clear();
            if (!string.IsNullOrEmpty(nombre))
                inputNombre.SendKeys(nombre);

            var selectTipo = new SelectElement(_driver.FindElement(_filtroTipo));
            if (string.IsNullOrEmpty(tipo))
                selectTipo.SelectByValue("");
            else
                selectTipo.SelectByText(tipo);

            _driver.FindElement(_botonBuscar).Click();
            Esperar();
        }

        // Añade una impresora al carrito de reserva (paso 3)
        public void AnadirImpresora(string nombreImpresora)
        {
            By boton = By.XPath($"//table[@id='TablaImpresoras']//tr[td[normalize-space()='{nombreImpresora}']]//button");
            WaitForBeingClickable(boton);
            _driver.FindElement(boton).Click();
            Esperar();
        }

        public void QuitarImpresora(string nombreImpresora)
        {
            By boton = By.XPath($"//ul[@id='CarritoImpresoras']//li[contains(normalize-space(.),'{nombreImpresora}')]//button");
            WaitForBeingClickable(boton);
            _driver.FindElement(boton).Click();
            Esperar();
        }

        // tiempo: el texto que se ve en el desplegable ("1 hora", "2 horas", ..., "1 día", "2 días")
        public void CambiarTiempoReserva(string nombreImpresora, string tiempo)
        {
            By select = By.XPath($"//ul[@id='CarritoImpresoras']//li[contains(normalize-space(.),'{nombreImpresora}')]//select");
            WaitForBeingVisible(select);
            new SelectElement(_driver.FindElement(select)).SelectByText(tiempo);
            Esperar();
        }

        public void PulsarReservar()
        {
            WaitForBeingClickable(_botonReservar);
            _driver.FindElement(_botonReservar).Click();
        }

        // Cada fila: nombre, modelo, tipo (y opcionalmente el resto de columnas que no cambian)
        public bool CheckListaImpresoras(List<string[]> filasEsperadas)
        {
            return CheckBodyTable(filasEsperadas, _tablaImpresoras);
        }

        public bool CheckNoHayImpresoras(string mensajeEsperado)
        {
            WaitForBeingVisible(_noHayImpresoras);
            var mensajeActual = _driver.FindElement(_noHayImpresoras).Text;
            if (!mensajeActual.Contains(mensajeEsperado))
                _output.WriteLine($"Error: esperado '{mensajeEsperado}', actual '{mensajeActual}'");
            return mensajeActual.Contains(mensajeEsperado);
        }

        public bool CheckCarritoVacio()
        {
            WaitForBeingVisible(_carritoVacio);
            return _driver.FindElement(_carritoVacio).Displayed;
        }

        public bool CheckImpresoraEnCarrito(string nombreImpresora)
        {
            WaitForBeingVisible(_carrito);
            By linea = By.XPath($"//ul[@id='CarritoImpresoras']//li[contains(normalize-space(.),'{nombreImpresora}')]");
            return _driver.FindElements(linea).Count == 1 && _driver.FindElement(linea).Displayed;
        }

        public bool CheckPrecioTotal(string precioEsperado)
        {
            WaitForBeingVisible(_precioTotal);
            return _driver.FindElement(_precioTotal).Text == precioEsperado;
        }

        public bool CheckSubtotal(string nombreImpresora, string subtotalEsperado)
        {
            By subtotal = By.XPath(
                $"//ul[@id='CarritoImpresoras']//li[contains(normalize-space(.),'{nombreImpresora}')]//span[starts-with(@id,'subtotal_')]");
            WaitForBeingVisible(subtotal);
            return _driver.FindElement(subtotal).Text == subtotalEsperado;
        }

        public bool BotonAnadirHabilitado(string nombreImpresora)
        {
            By boton = By.XPath($"//table[@id='TablaImpresoras']//tr[td[normalize-space()='{nombreImpresora}']]//button");
            WaitForBeingVisible(boton);
            return _driver.FindElement(boton).Enabled;
        }

        public bool BotonReservarHabilitado()
        {
            WaitForBeingVisible(_botonReservar);
            return _driver.FindElement(_botonReservar).Enabled;
        }

        // Blazor necesita un momento para volver a pintar la página tras cada acción
        private void Esperar() => System.Threading.Thread.Sleep(1000);
    }
}
