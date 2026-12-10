using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.EncargarImpresion
{
    public class SelectPiezas3DForEncargo_PO : PageObject
    {
        private readonly By _inputNombre = By.Id("inputNombre");
        private readonly By _selectCategoria = By.Id("selectCategoria");
        private readonly By _buttonBuscar = By.Id("searchPiezas");
        private readonly By _tablePiezas = By.Id("TableOfPiezas3D");
        private readonly By _noPiezasMessage = By.Id("noPiezasMessage");
        private readonly By _buttonEncargar = By.Id("encargarPiezasButton");

        public SelectPiezas3DForEncargo_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) { }

        public void EsperarPagina()
        {
            WaitForBeingVisible(_inputNombre);
            WaitForBeingVisible(_tablePiezas);
        }

        public void FiltrarPiezas(string nombre, string categoria)
        {
            WaitForBeingVisible(_inputNombre);

            var input = _driver.FindElement(_inputNombre);
            input.Clear();
            if (!string.IsNullOrEmpty(nombre))
                input.SendKeys(nombre);

            var select = new SelectElement(_driver.FindElement(_selectCategoria));
            select.SelectByValue(categoria ?? "");

            WaitForBeingClickable(_buttonBuscar);
            _driver.FindElement(_buttonBuscar).Click();

            // Espera a que termine de renderizar la tabla o el mensaje de sin resultados
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.Until(d => d.FindElements(_tablePiezas).Count > 0 || d.FindElements(_noPiezasMessage).Count > 0);
        }

        public bool CheckListaPiezas(List<string[]> expectedPiezas)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));

            try
            {
                wait.Until(d =>
                {
                    var rows = d.FindElement(_tablePiezas)
                                .FindElement(By.TagName("tbody"))
                                .FindElements(By.TagName("tr"));
                    return rows.Count == expectedPiezas.Count;
                });
            }
            catch (WebDriverTimeoutException)
            {
                // Si tras 15s no coincide el número de filas, dejamos que CheckBodyTable imprima el detalle del fallo
            }

            return CheckBodyTable(expectedPiezas, _tablePiezas);
        }

        public bool CheckNoHayPiezas(string mensajeEsperado)
        {
            WaitForBeingVisible(_noPiezasMessage);
            return _driver.FindElement(_noPiezasMessage).Text.Contains(mensajeEsperado);
        }

        public void AnadirPieza(string nombrePieza)
        {
            By botonAnadir = By.XPath($"//table[@id='TableOfPiezas3D']//tbody/tr[td[1][normalize-space()='{nombrePieza}']]//button");
            WaitForBeingClickable(botonAnadir);
            _driver.FindElement(botonAnadir).Click();
            WaitForBeingVisible(_buttonEncargar);
        }

        public void QuitarPieza(string nombrePieza)
        {
            By botonQuitar = By.XPath($"//div[contains(@class,'card-body')]//div[span[contains(normalize-space(),'{nombrePieza}')]]//button");
            WaitForBeingClickable(botonQuitar);
            _driver.FindElement(botonQuitar).Click();
        }

        public bool CarritoOculto()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            return wait.Until(d =>
            {
                var btns = d.FindElements(_buttonEncargar);
                return btns.Count == 0 || !btns[0].Displayed;
            });
        }

        public void PulsarEncargar()
        {
            WaitForBeingClickable(_buttonEncargar);
            _driver.FindElement(_buttonEncargar).Click();
        }
    }
}