using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.EncargarImpresion
{
    public class CreateEncargoImpresion_PO : PageObject
    {
        private readonly By _inputNombre = By.Id("NombreCliente");
        private readonly By _inputApellidos = By.Id("ApellidosCliente");
        private readonly By _inputDireccion = By.Id("DireccionEnvio");
        private readonly By _inputTelefono = By.Id("NumeroTelefono");
        private readonly By _selectMetodoPago = By.Id("MetodoPago");
        private readonly By _inputDescripcion = By.Id("Descripcion");
        private readonly By _totalPrice = By.Id("TotalPrice");
        private readonly By _buttonModifyPiezas = By.Id("ModifyPiezas");
        private readonly By _tableItems = By.Id("TableOfEncargoItems");
        private readonly By _buttonSubmit = By.Id("Submit");
        private readonly By _dialogModal = By.Id("DialogModal");
        private readonly By _dialogOk = By.Id("DialogOK");
        private readonly By _validationSummary = By.Id("ValidationSummary");
        private readonly By _errorsShown = By.Id("ErrorsShown");

        public CreateEncargoImpresion_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) { }

        public void EsperarPagina()
        {
            WaitForBeingVisible(_inputNombre);
            WaitForBeingVisible(_buttonSubmit);
        }

        public void RellenarDatos(string nombre, string apellidos, string direccion,
            string telefono, string metodoPago, string descripcion = "")
        {
            EscribirEn(_inputNombre, nombre);
            EscribirEn(_inputApellidos, apellidos);
            EscribirEn(_inputDireccion, direccion);
            EscribirEn(_inputTelefono, telefono);

            if (!string.IsNullOrEmpty(metodoPago))
            {
                var select = new SelectElement(_driver.FindElement(_selectMetodoPago));
                select.SelectByValue(metodoPago);
            }

            EscribirEn(_inputDescripcion, descripcion);
        }

        public void EscribirNombre(string nombre) => EscribirEn(_inputNombre, nombre);

        private void EscribirEn(By locator, string texto)
        {
            WaitForBeingVisible(locator);
            var el = _driver.FindElement(locator);
            el.Click();
            el.SendKeys(Keys.Control + "a");
            el.SendKeys(Keys.Backspace);
            if (!string.IsNullOrEmpty(texto))
                el.SendKeys(texto);
        }

        public void CambiarMaterial(string nombrePieza, string materialId)
        {
            By selectMaterial = By.XPath($"//table[@id='TableOfEncargoItems']//tbody/tr[td[1][normalize-space()='{nombrePieza}']]//select");
            WaitForBeingVisible(selectMaterial);
            var select = new SelectElement(_driver.FindElement(selectMaterial));
            select.SelectByValue(materialId);
        }

        public void CambiarCantidad(string nombrePieza, int cantidad)
        {
            By inputCantidad = By.XPath($"//table[@id='TableOfEncargoItems']//tbody/tr[td[1][normalize-space()='{nombrePieza}']]//input");
            WaitForBeingVisible(inputCantidad);
            var input = _driver.FindElement(inputCantidad);
            input.Click();
            input.SendKeys(Keys.Control + "a");
            input.SendKeys(Keys.Backspace);
            input.SendKeys(cantidad.ToString());
            input.SendKeys(Keys.Tab);
        }

        public void PulsarConfirmarYGuardar()
        {
            WaitForBeingClickable(_buttonSubmit);
            _driver.FindElement(_buttonSubmit).Click();
            WaitForBeingVisible(_dialogModal);
            WaitForBeingClickable(_dialogOk);
            _driver.FindElement(_dialogOk).Click();
        }

        public void PulsarConfirmarSinModal()
        {
            WaitForBeingClickable(_buttonSubmit);
            _driver.FindElement(_buttonSubmit).Click();
        }

        public void PulsarModificarPiezas()
        {
            WaitForBeingClickable(_buttonModifyPiezas);
            _driver.FindElement(_buttonModifyPiezas).Click();
        }

        public bool CheckValidationError(string mensajeEsperado)
        {
            WaitForBeingVisible(_validationSummary);
            return _driver.FindElement(_validationSummary).Text.Contains(mensajeEsperado);
        }

        public bool CheckApiError(string mensajeEsperado)
        {
            WaitForBeingVisible(_errorsShown);
            return _driver.FindElement(_errorsShown).Text.Contains(mensajeEsperado);
        }

        public bool CheckNombre(string nombreEsperado)
        {
            WaitForBeingVisible(_inputNombre);
            return _driver.FindElement(_inputNombre).GetAttribute("value") == nombreEsperado;
        }

        public bool CheckPrecioTotal(string precioEsperado)
        {
            WaitForBeingVisible(_totalPrice);
            return _driver.FindElement(_totalPrice).Text.Contains(precioEsperado);
        }

        public bool CheckPiezaEnTabla(string nombrePieza)
        {
            WaitForBeingVisible(_tableItems);
            return _driver.FindElement(_tableItems).Text.Contains(nombrePieza);
        }
    }
}