using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ComprarModelos3D
{
    // PageObject de la página Seleccionar modelos 3D
    public class SeleccionarModelos3D_PO : PageObject
    {
        private By _filtroNombre = By.Id("filtroNombre");
        private By _filtroCategoria = By.Id("filtroCategoria");
        private By _botonBuscar = By.Id("buscarModelos3D");
        private By _tablaModelos = By.Id("TablaModelos3D");
        private By _noHayModelos = By.Id("NoHayModelos3D");
        private By _carritoVacio = By.Id("CarritoVacio");
        private By _precioTotal = By.Id("PrecioTotal");
        private By _botonComprar = By.Id("comprarModelos3D");

        public SeleccionarModelos3D_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        public void EsperarPagina()
        {
            WaitForBeingVisible(_botonComprar);
        }

        public void FiltrarModelos(string nombre, string categoria)
        {
            WaitForBeingVisible(_filtroNombre);
            var inputNombre = _driver.FindElement(_filtroNombre);
            inputNombre.Clear();
            inputNombre.SendKeys(nombre);

            var selectCategoria = new SelectElement(_driver.FindElement(_filtroCategoria));
            if (string.IsNullOrEmpty(categoria))
                selectCategoria.SelectByValue("");
            else
                selectCategoria.SelectByText(categoria);

            _driver.FindElement(_botonBuscar).Click();
            Esperar();
        }

        public void AnadirModelo(string nombreModelo)
        {
            By boton = By.XPath($"//table[@id='TablaModelos3D']//tr[td[normalize-space()='{nombreModelo}']]//button");
            WaitForBeingClickable(boton);
            _driver.FindElement(boton).Click();
            Esperar();
        }

        public void QuitarModelo(string nombreModelo)
        {
            By boton = By.XPath($"//ul[@id='CarritoModelos3D']//li[contains(normalize-space(.),'{nombreModelo}')]//button");
            WaitForBeingClickable(boton);
            _driver.FindElement(boton).Click();
            Esperar();
        }

        public void PulsarComprar()
        {
            WaitForBeingClickable(_botonComprar);
            _driver.FindElement(_botonComprar).Click();
        }

        public bool CheckListaModelos(List<string[]> filasEsperadas)
        {
            return CheckBodyTable(filasEsperadas, _tablaModelos);
        }

        public bool CheckNoHayModelos(string mensajeEsperado)
        {
            WaitForBeingVisible(_noHayModelos);
            return _driver.FindElement(_noHayModelos).Text.Contains(mensajeEsperado);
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

        public bool BotonComprarHabilitado()
        {
            WaitForBeingVisible(_botonComprar);
            return _driver.FindElement(_botonComprar).Enabled;
        }

        // Blazor necesita un momento para volver a pintar la página tras cada acción
        private void Esperar() => System.Threading.Thread.Sleep(1000);
    }
}