using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ComprarModelos3D
{
    // Pruebas funcionales del caso de uso Comprar modelos 3D
    // Los identificadores UCM3D_X corresponden al documento "Casos de Prueba - Comprar modelos 3D"
    public class UCM3D_UIT : UC_UIT
    {
        private const string Email = "peter@uclm.es";
        private const string Password = "OtherPass12$";

        private const string Nombre = "Peter";
        private const string Apellidos = "Jackson";
        private const string Direccion = "Campus Universitario s/n, Albacete";

        private readonly SeleccionarModelos3D_PO _seleccionarPO;
        private readonly ComprarModelos3D_PO _comprarPO;
        private readonly DetalleCompraModelos3D_PO _detallePO;

        // Lista de modelos 3D disponibles (SeedData)
        private readonly string[] _dragon = { "Dragón articulado", "Miniaturas", "Uso personal", "STL", "12,99 €" };
        private readonly string[] _maceta = { "Maceta geométrica", "Decoración", "Creative Commons", "3MF", "6,75 €" };

        public UCM3D_UIT(ITestOutputHelper output) : base(output)
        {
            _seleccionarPO = new SeleccionarModelos3D_PO(_driver, _output);
            _comprarPO = new ComprarModelos3D_PO(_driver, _output);
            _detallePO = new DetalleCompraModelos3D_PO(_driver, _output);
        }

        // Precondición: el cliente ha iniciado sesión y abre Comprar modelos 3D en el menú (paso 1)
        private void Precondicion_IniciarSesionYAbrirComprarModelos3D()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            // Inicio de sesión
            _driver.Navigate().GoToUrl(_URI + "Account/Login");
            wait.Until(d => d.FindElements(By.Id("Input.Email")).Count > 0);
            _driver.FindElement(By.Id("Input.Email")).SendKeys(Email);
            _driver.FindElement(By.Id("Input.Password")).SendKeys(Password);
            _driver.FindElement(By.CssSelector("form button[type='submit'].btn-primary")).Click();

            // Esperamos a salir de la página de login (si no sale, el usuario o la contraseña no son válidos)
            wait.Until(d => !d.Url.Contains("Account/Login", StringComparison.OrdinalIgnoreCase));
            _output.WriteLine($"Sesión iniciada. URL actual: {_driver.Url}");

            // Paso 1: el cliente selecciona Comprar modelos 3D en el menú
            By enlaceMenu = By.Id("ComprarModelos3DNavLink");
            wait.Until(d => d.FindElements(enlaceMenu).Count > 0);
            var enlace = _driver.FindElement(enlaceMenu);
            if (enlace.Displayed)
                enlace.Click();
            else
                _driver.Navigate().GoToUrl(_URI + "comprarmodelos3d/seleccionarmodelos3d");

            _seleccionarPO.EsperarPagina();
        }

        private void IrAComprarCon(params string[] modelos)
        {
            foreach (var modelo in modelos)
                _seleccionarPO.AnadirModelo(modelo);
            _seleccionarPO.PulsarComprar();
            _comprarPO.EsperarPagina();
        }

        // ---------- Esc-1: Compra realizada correctamente (FB) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCM3D_1_CompraConTarjetaDeCredito()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirComprarModelos3D();
            IrAComprarCon("Dragón articulado", "Engranaje de repuesto");

            // Act
            _comprarPO.RellenarDatos(Nombre, Apellidos, Direccion, "Tarjeta de crédito", "Para imprimir en clase");
            _comprarPO.PulsarConfirmar();

            // Assert
            Assert.True(_detallePO.CheckCompraRealizada());
            Assert.True(_detallePO.CheckDato("NombreApellidos", "Peter Jackson"));
            Assert.True(_detallePO.CheckDato("CorreoElectronico", Email));
            Assert.True(_detallePO.CheckDato("DireccionFacturacion", Direccion));
            Assert.True(_detallePO.CheckDato("MetodoPago", "Tarjeta de crédito"));
            Assert.True(_detallePO.CheckDato("Descripcion", "Para imprimir en clase"));
            Assert.True(_detallePO.CheckDato("PrecioTotal", "16,19 €"));
            Assert.True(_detallePO.CheckModelosComprados(new List<string[]> {
                new[] { "Dragón articulado", "Miniaturas", "STL", "Uso personal" },
                new[] { "Engranaje de repuesto", "Repuestos", "STL", "Uso comercial" }
            }));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCM3D_2_CompraConPayPal()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirComprarModelos3D();
            IrAComprarCon("Engranaje de repuesto");

            // Act
            _comprarPO.RellenarDatos(Nombre, Apellidos, Direccion, "PayPal", "");
            _comprarPO.PulsarConfirmar();

            // Assert
            Assert.True(_detallePO.CheckCompraRealizada());
            Assert.True(_detallePO.CheckDato("NombreApellidos", "Peter Jackson"));
            Assert.True(_detallePO.CheckDato("MetodoPago", "PayPal"));
            Assert.True(_detallePO.CheckDato("Descripcion", "-"));
            Assert.True(_detallePO.CheckDato("PrecioTotal", "3,20 €"));
            Assert.True(_detallePO.CheckModelosComprados(new List<string[]> {
                new[] { "Engranaje de repuesto", "Repuestos", "STL", "Uso comercial" }
            }));
        }

        // ---------- Esc-3: Filtrar modelos 3D (FB + FA 2.1) ----------

        public static IEnumerable<object[]> DatosFiltros()
        {
            // UCM3D_3: filtrar por nombre
            yield return new object[] { "UCM3D_3", "Dragón", "", new[] { "Dragón articulado", "Miniaturas", "Uso personal", "STL", "12,99 €" } };
            // UCM3D_4: filtrar por categoría
            yield return new object[] { "UCM3D_4", "", "Repuestos", new[] { "Engranaje de repuesto", "Repuestos", "Uso comercial", "STL", "3,20 €" } };
            // UCM3D_5: filtrar por nombre y categoría
            yield return new object[] { "UCM3D_5", "Soporte", "Accesorios", new[] { "Soporte para móvil", "Accesorios", "Uso comercial", "OBJ", "4,50 €" } };
        }

        [Theory]
        [MemberData(nameof(DatosFiltros))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCM3D_3_4_5_FiltrarModelos(string idCaso, string nombre, string categoria, string[] filaEsperada)
        {
            _output.WriteLine($"Caso de prueba: {idCaso}");

            // Arrange
            Precondicion_IniciarSesionYAbrirComprarModelos3D();

            // Act
            _seleccionarPO.FiltrarModelos(nombre, categoria);

            // Assert
            Assert.True(_seleccionarPO.CheckListaModelos(new List<string[]> { filaEsperada }));
        }

        // ---------- Esc-2: No hay modelos 3D disponibles (FB + FA 2.2) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCM3D_6_NoHayModelosDisponibles()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirComprarModelos3D();

            // Act
            _seleccionarPO.FiltrarModelos("zzz", "");

            // Assert
            Assert.True(_seleccionarPO.CheckNoHayModelos("No hay modelos 3D disponibles para comprar."));
        }

        // ---------- Esc-4: Carrito de compra vacío (FB + FA 5) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCM3D_7_CarritoVacioBotonComprarDesactivado()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirComprarModelos3D();

            // Act
            _seleccionarPO.AnadirModelo("Dragón articulado");
            _seleccionarPO.QuitarModelo("Dragón articulado");

            // Assert
            Assert.True(_seleccionarPO.CheckCarritoVacio());
            Assert.True(_seleccionarPO.CheckPrecioTotal("0,00 €"));
            Assert.False(_seleccionarPO.BotonComprarHabilitado());
        }

        // ---------- Esc-5: Datos obligatorios sin rellenar (FB + FA 7.1) ----------

        [Theory]
        [InlineData("UCM3D_8", "", "Jackson", "Campus Universitario s/n, Albacete", "Error! El nombre es obligatorio.")]
        [InlineData("UCM3D_9", "Peter", "", "Campus Universitario s/n, Albacete", "Error! Los apellidos son obligatorios.")]
        [InlineData("UCM3D_10", "Peter", "Jackson", "", "Error! La dirección de facturación es obligatoria.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCM3D_8_9_10_DatosObligatoriosSinRellenar(string idCaso, string nombre, string apellidos, string direccion, string errorEsperado)
        {
            _output.WriteLine($"Caso de prueba: {idCaso}");

            // Arrange
            Precondicion_IniciarSesionYAbrirComprarModelos3D();
            IrAComprarCon("Dragón articulado");

            // Act
            _comprarPO.RellenarDatos(nombre, apellidos, direccion, "Tarjeta de crédito", "");
            _comprarPO.PulsarConfirmar();

            // Assert
            Assert.True(_comprarPO.CheckError(errorEsperado));
        }

        // ---------- Esc-6: Modificar los modelos 3D seleccionados (FB + FA 7.2) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCM3D_11_ModificarModelosSinPerderDatos()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirComprarModelos3D();
            IrAComprarCon("Dragón articulado");
            _comprarPO.EscribirNombre(Nombre);

            // Act
            _comprarPO.PulsarModificar();
            _seleccionarPO.EsperarPagina();
            IrAComprarCon("Maceta geométrica");

            // Assert
            Assert.True(_comprarPO.CheckModelosSeleccionados(new List<string[]> { _dragon, _maceta }));
            Assert.True(_comprarPO.CheckNombre(Nombre));
            Assert.True(_comprarPO.CheckPrecioTotal("19,74 €"));
        }

        // ---------- Esc-7: Cambiar la cantidad de licencias (FB + FA 7.3) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCM3D_12_AumentarCantidadDeLicencias()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirComprarModelos3D();
            IrAComprarCon("Dragón articulado", "Engranaje de repuesto");

            // Act
            _comprarPO.CambiarLicencias("Dragón articulado", 3);

            // Assert
            Assert.True(_comprarPO.CheckSubtotal("Dragón articulado", "38,97 €"));
            Assert.True(_comprarPO.CheckPrecioTotal("42,17 €"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCM3D_13_CantidadDeLicenciasIgualACero()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirComprarModelos3D();
            IrAComprarCon("Dragón articulado");
            _comprarPO.RellenarDatos(Nombre, Apellidos, Direccion, "Tarjeta de crédito", "");

            // Act
            _comprarPO.CambiarLicencias("Dragón articulado", 0);
            _comprarPO.PulsarConfirmar();

            // Assert
            Assert.True(_comprarPO.CheckError("Error! La cantidad de licencias del modelo Dragón articulado debe ser al menos 1"));
        }

        // ---------- Esc-8: Licencia que expira en el próximo mes (FB + FA 7.4) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCM3D_14_AvisoLicenciaQueExpiraEnElProximoMes()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirComprarModelos3D();
            IrAComprarCon("Maceta geométrica");

            // Act
            _comprarPO.RellenarDatos(Nombre, Apellidos, Direccion, "Tarjeta de crédito", "");
            _comprarPO.PulsarConfirmar();

            // Assert
            Assert.True(_detallePO.CheckCompraRealizada());
            Assert.True(_detallePO.CheckAvisoLicencia("Maceta geométrica", "Creative Commons"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCM3D_15_SinAvisoDeLicencias()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirComprarModelos3D();
            IrAComprarCon("Engranaje de repuesto");

            // Act
            _comprarPO.RellenarDatos(Nombre, Apellidos, Direccion, "Tarjeta de crédito", "");
            _comprarPO.PulsarConfirmar();

            // Assert
            Assert.True(_detallePO.CheckCompraRealizada());
            Assert.Equal(0, _detallePO.NumeroAvisosLicencia());
        }

                // UCM3D_16 
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCM3D_16_Examen()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirComprarModelos3D();                 // login con Peter y entrar en Comprar Modelos 3D

            // Act
            _seleccionarPO.FiltrarModelos("", "Repuestos");                     // filtrar por categoría
            _seleccionarPO.AnadirModelo("Engranaje de repuesto");               // añadir al carrito
           
            _seleccionarPO.FiltrarModelos("Dragón", "");                        // filtrar por nombre
            _seleccionarPO.AnadirModelo("Dragón articulado");                   // añadir al carrito
            
            _seleccionarPO.PulsarComprar();                                     // ir a la compra
             _comprarPO.PulsarModificar();                                      // ir de nuevo a modificar
             _seleccionarPO.EsperarPagina();

            _seleccionarPO.QuitarModelo("Engranaje de repuesto");                   // quitar el primero del carrito

            _seleccionarPO.PulsarComprar();                                     // ir a la compra

            _comprarPO.RellenarDatos(Nombre, Apellidos, Direccion, "PayPal", "Para imprimir en clase");   // rellenar todos los campos
            _comprarPO.PulsarConfirmar();                                       // confirmar y pagar

            // Assert
            Assert.True(_detallePO.CheckCompraRealizada());                                 // compra realizada
            Assert.True(_detallePO.CheckDato("NombreApellidos", "Peter Jackson"));          // nombre y apellidos
            Assert.True(_detallePO.CheckDato("CorreoElectronico", Email));                  // correo del cliente
            Assert.True(_detallePO.CheckDato("DireccionFacturacion", Direccion));           // dirección
            Assert.True(_detallePO.CheckDato("MetodoPago", "PayPal"));                      // método de pago
            Assert.True(_detallePO.CheckDato("Descripcion", "Para imprimir en clase"));     // descripción
            Assert.True(_detallePO.CheckDato("PrecioTotal", "12,99 €"));                     // total (solo el Engranaje)
            Assert.True(_detallePO.CheckModelosComprados(new List<string[]> {               // modelos comprados
                new[] { "Dragón articulado", "Miniaturas", "STL", "Uso personal" }
            }));
        }

    }
}