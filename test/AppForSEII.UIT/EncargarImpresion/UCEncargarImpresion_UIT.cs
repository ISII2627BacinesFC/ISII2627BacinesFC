using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.EncargarImpresion
{
    public class UCEncargarImpresion_UIT : UC_UIT
    {
        private const string Email = "peter@uclm.es";
        private const string Password = "OtherPass12$";

        private const string Nombre = "Peter";
        private const string Apellidos = "Jackson";
        private const string Direccion = "Campus Universitario s/n, Albacete";
        private const string TelefonoValido = "612345678";

        private readonly SelectPiezas3DForEncargo_PO _selectPO;
        private readonly CreateEncargoImpresion_PO _createPO;
        private readonly DetailEncargoImpresion_PO _detailPO;

        public UCEncargarImpresion_UIT(ITestOutputHelper output) : base(output)
        {
            _selectPO = new SelectPiezas3DForEncargo_PO(_driver, _output);
            _createPO = new CreateEncargoImpresion_PO(_driver, _output);
            _detailPO = new DetailEncargoImpresion_PO(_driver, _output);
        }

        private void Precondicion_IniciarSesionYAbrirSelectPiezas()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));

            _driver.Navigate().GoToUrl(_URI + "Account/Login");
            wait.Until(d => d.FindElements(By.Id("Input.Email")).Count > 0);
            _driver.FindElement(By.Id("Input.Email")).SendKeys(Email);
            _driver.FindElement(By.Id("Input.Password")).SendKeys(Password);
            _driver.FindElement(By.CssSelector("form button[type='submit'].btn-primary")).Click();

            wait.Until(d => !d.Url.Contains("Account/Login", StringComparison.OrdinalIgnoreCase));

            By enlaceMenu = By.Id("CreateEncargoNavLink");
            wait.Until(d =>
            {
                var el = d.FindElement(enlaceMenu);
                if (el.Displayed && el.Enabled)
                {
                    el.Click();
                    return true;
                }
                d.Navigate().GoToUrl(_URI + "encargo/selectpiezas3d");
                return true;
            });

            wait.Until(d => d.Url.Contains("encargo/selectpiezas3d", StringComparison.OrdinalIgnoreCase));

            // Si en el arranque en frío la navegación mejorada no montó el formulario, forzamos carga limpia
            var shortWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(8));
            shortWait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
            try
            {
                shortWait.Until(d => d.FindElement(By.Id("inputNombre")).Displayed);
            }
            catch (WebDriverTimeoutException)
            {
                _output.WriteLine($"Reintentando carga de SelectPiezas3D. URL actual: {_driver.Url}");
                _driver.Navigate().GoToUrl(_URI + "encargo/selectpiezas3d");
            }

            _selectPO.EsperarPagina();
        }
        private void IrACreateCon(params string[] piezas)
        {
            foreach (var pieza in piezas)
                _selectPO.AnadirPieza(pieza);
            _selectPO.PulsarEncargar();
            _createPO.EsperarPagina();
        }

        // ---------- Flujo Básico: Encargo completo (Select -> Create -> Details) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_Encargo_1_FlujoBasicoTarjetaCredito()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirSelectPiezas();
            IrACreateCon("Engranaje pequeño", "Miniatura de Pegaso");

            // Act

            _createPO.CambiarCantidad("Engranaje pequeño", 2);
            _createPO.RellenarDatos(Nombre, Apellidos, Direccion, TelefonoValido, "TarjetaCredito", "Impresión urgente");
            _createPO.PulsarConfirmarYGuardar();

            // Assert
            Assert.True(_detailPO.CheckEncargoRealizado());
            Assert.True(_detailPO.CheckDato("NombreApellidos", $"{Nombre} {Apellidos}"));
            Assert.True(_detailPO.CheckDato("DireccionEnvio", Direccion));
            Assert.True(_detailPO.CheckDato("NumeroTelefono", TelefonoValido));
            Assert.True(_detailPO.CheckDato("MetodoPago", "TarjetaCredito"));
            Assert.True(_detailPO.CheckDato("Descripcion", "Impresión urgente"));
            Assert.True(_detailPO.CheckDato("PrecioTotal", $"{9.71:0.00} €"));
            Assert.True(_detailPO.CheckPiezasEncargadas(new List<string[]> {
                new[] { "Engranaje pequeño", "PETG", "2", $"{2.73:0.00} €", $"{5.46:0.00} €" },
                new[] { "Miniatura de Pegaso", "PLA", "1", $"{4.25:0.00} €", $"{4.25:0.00} €" }
            }));
        }

        // Prueba Sprint3 Autoría:
        // ----
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void sprint3Autoria()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirSelectPiezas();

            // Act
            _selectPO.FiltrarPiezas("","HerramientasYAccesorios");
            _selectPO.AnadirPieza("Soporte de camara");
            _selectPO.FiltrarPiezas("Engranaje pequeñó","");
            _selectPO.AnadirPieza("Engranaje pequeño");

            //_selectPO.FiltrarPiezas(nombre, categoria);
            _createPO.PulsarConfirmarYGuardar();
            _createPO.EsperarPagina();

            //Volvemos a modificar piezas para eliminar una
            _createPO.PulsarModificarPiezas();
            _selectPO.QuitarPieza("Soporte de camara");

            //Volvemos a confirmar cambios
            _createPO.PulsarConfirmarYGuardar();
            _createPO.EsperarPagina();

            // Assert
             Assert.True(_detailPO.CheckEncargoRealizado());
             Assert.True(_detailPO.CheckPiezasEncargadas(new List<string[]> {
                new[] { "Engranaje pequeño", "PETG", "2", $"{2.73:0.00} €", $"{5.46:0.00} €" },
            }));
        }
        //------------------------------------------------------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_Encargo_2_FlujoBasicoPayPalYVolverASelect()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirSelectPiezas();
            IrACreateCon("Miniatura de Pegaso");

            // Act
            _createPO.RellenarDatos(Nombre, Apellidos, Direccion, TelefonoValido, "PayPal", "");
            _createPO.PulsarConfirmarYGuardar();

            // Assert
            Assert.True(_detailPO.CheckEncargoRealizado());
            Assert.True(_detailPO.CheckDato("MetodoPago", "PayPal"));
            Assert.True(_detailPO.CheckDato("PrecioTotal", $"{4.25:0.00} €"));

            _detailPO.PulsarRealizarOtroEncargo();
            _selectPO.EsperarPagina();
            Assert.True(_selectPO.CarritoOculto());
        }

        // ---------- Flujo Alternativo: Filtros en Select ----------

        public static IEnumerable<object[]> DatosFiltros()
        {
            yield return new object[] { "Pegaso", "", new[] { "Miniatura de Pegaso", "MiniaturasYMaquetas", $"{85}", "PLA", $"{4.25:0.00} €" } };
            yield return new object[] { "", "Repuestos", new[] { "Engranaje pequeño", "Repuestos", $"{45.5}", "PETG", $"{2.73:0.00} €" } };
            yield return new object[] { "Soporte", "HerramientasYAccesorios", new[] { "Soporte de camara", "HerramientasYAccesorios", $"{120}", "PLA", $"{6.00:0.00} €" } };
        }

        [Theory]
        [MemberData(nameof(DatosFiltros))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_Encargo_3_4_5_FiltrarPiezas3D(string nombre, string categoria, string[] filaEsperada)
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirSelectPiezas();

            // Act
            
            _selectPO.FiltrarPiezas(nombre, categoria);

            // Assert
            Assert.True(_selectPO.CheckListaPiezas(new List<string[]> { filaEsperada }));
        }




        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_Encargo_6_FiltroSinResultados()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirSelectPiezas();

            // Act
            _selectPO.FiltrarPiezas("PiezaInexistenteXYZ", "");

            // Assert
            Assert.True(_selectPO.CheckNoHayPiezas("No se han encontrado piezas 3D con esos criterios."));
        }

        // ---------- Flujo Alternativo: Carrito vacío en Select ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_Encargo_7_CarritoVacioOcultaBotonEncargar()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirSelectPiezas();

            // Act
            _selectPO.AnadirPieza("Miniatura de Pegaso");
            _selectPO.QuitarPieza("Miniatura de Pegaso");

            // Assert
            Assert.True(_selectPO.CarritoOculto());
        }

        // ---------- Flujo Alternativo: Campos obligatorios vacíos en Create ----------

        [Theory]
        [InlineData("", "Jackson", "Campus s/n", "612345678", "The NombreCliente field is required.")]
        [InlineData("Peter", "", "Campus s/n", "612345678", "The ApellidosCliente field is required.")]
        [InlineData("Peter", "Jackson", "", "612345678", "The DireccionEnvio field is required.")]
        [InlineData("Peter", "Jackson", "Campus s/n", "", "The NumeroTelefono field is required.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_Encargo_8_DatosObligatoriosVacios(string nombre, string apellidos, string direccion, string telefono, string errorEsperado)
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirSelectPiezas();
            IrACreateCon("Miniatura de Pegaso");


            // Act
            _createPO.RellenarDatos(nombre, apellidos, direccion, telefono, "TarjetaCredito");
            _createPO.PulsarConfirmarSinModal();

            // Assert
            Assert.True(_createPO.CheckValidationError(errorEsperado));
        }

        // ---------- Flujo Alternativo: Validaciones de la API (Teléfono y Material) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_Encargo_9_TelefonoLongitudIncorrecta()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirSelectPiezas();
            IrACreateCon("Miniatura de Pegaso");

            // Act
            _createPO.RellenarDatos(Nombre, Apellidos, Direccion, "12345", "TarjetaCredito");
            _createPO.PulsarConfirmarYGuardar();

            // Assert
            Assert.True(_createPO.CheckApiError("El teléfono debe tener 9 dígitos"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_Encargo_10_MaterialNoValidoParaPieza()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirSelectPiezas();
            IrACreateCon("Engranaje pequeño");

            // Act: Engranaje pequeño solo admite PETG (3); le ponemos PLA (1)
            _createPO.CambiarMaterial("Engranaje pequeño", "1");
            _createPO.RellenarDatos(Nombre, Apellidos, Direccion, TelefonoValido, "TarjetaCredito");
            _createPO.PulsarConfirmarYGuardar();

            // Assert
            Assert.True(_createPO.CheckApiError("no es válido"));
        }

        // ---------- Flujo Alternativo: Modificar piezas sin perder datos ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_Encargo_11_ModificarPiezasSinPerderDatos()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirSelectPiezas();
            IrACreateCon("Engranaje pequeño");
            _createPO.EscribirNombre(Nombre);

            // Act
            _createPO.PulsarModificarPiezas();
            _selectPO.EsperarPagina();
            IrACreateCon("Miniatura de Pegaso");

            // Assert
            Assert.True(_createPO.CheckNombre(Nombre));
            Assert.True(_createPO.CheckPiezaEnTabla("Engranaje pequeño"));
            Assert.True(_createPO.CheckPiezaEnTabla("Miniatura de Pegaso"));
            Assert.True(_createPO.CheckPrecioTotal($"{6.98:0.00}"));
        }

        // ---------- Flujo Alternativo: Encargo inexistente en Details (404) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_Encargo_12_DetalleEncargoInexistente()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirSelectPiezas();

            // Act
            _driver.Navigate().GoToUrl(_URI + "encargo/detailencargo?EncargoID=99999");

            // Assert
            Assert.True(_detailPO.CheckError("No existe ningún encargo de impresión con ID 99999"));
        }
    }
}