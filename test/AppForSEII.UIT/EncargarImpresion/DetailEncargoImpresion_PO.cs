using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.EncargarImpresion
{
    public class DetailEncargoImpresion_PO : PageObject
    {
        private readonly By _summaryTable = By.Id("EncargoSummary");
        private readonly By _piezasTable = By.Id("EncargoPiezas");
        private readonly By _errorsShown = By.Id("ErrorsShown");
        private readonly By _buttonNewEncargo = By.Id("NewEncargo");

        public DetailEncargoImpresion_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) { }

        public bool CheckEncargoRealizado()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.Url.Contains("/encargo/detailencargo", StringComparison.OrdinalIgnoreCase));
            WaitForBeingVisible(_summaryTable);
            WaitForBeingVisible(_piezasTable);
            return true;
        }

        public bool CheckDato(string idElemento, string valorEsperado)
        {
            By locator = By.Id(idElemento);
            WaitForBeingVisible(locator);
            var actual = _driver.FindElement(locator).Text.Trim();
            if (!actual.Contains(valorEsperado))
            {
                _output.WriteLine($"Error en {idElemento}: esperado '{valorEsperado}', actual '{actual}'");
                return false;
            }
            return true;
        }

        public bool CheckPiezasEncargadas(List<string[]> expectedLineas)
        {
            return CheckBodyTable(expectedLineas, _piezasTable);
        }

        public bool CheckError(string mensajeEsperado)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));

            return wait.Until(d =>
            {
                var el = d.FindElement(_errorsShown);
                return el.Displayed && el.Text.Contains(mensajeEsperado);
            });
        }

        public void PulsarRealizarOtroEncargo()
        {
            WaitForBeingClickable(_buttonNewEncargo);
            _driver.FindElement(_buttonNewEncargo).Click();
        }
    }
}