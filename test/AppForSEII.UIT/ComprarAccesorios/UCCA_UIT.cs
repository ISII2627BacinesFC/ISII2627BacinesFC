using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ComprarAccesorios
{
    // Pruebas funcionales del caso de uso Comprar accesorios para impresión 3D
    // Los identificadores UCCA_X corresponden al documento "Casos de Prueba - Comprar accesorios"
    public class UCCA_UIT : UC_UIT
    {
        private const string Email = "peter@uclm.es";
        private const string Password = "OtherPass12$";

        private const string Nombre = "Peter";
        private const string Apellidos = "Jackson";
        private const string Direccion = "Calle Mayor 1, Albacete";
        private const string Telefono = "600123456";

        // Accesorios del SeedData (nombre, categoría, compatibilidad)
        private const string Boquilla = "Boquilla de Latón 0.4mm";
        private const string BasePEI = "Base PEI Magnética";
        private const string Alicates = "Alicates de Corte de Precisión";
        private const string Kit = "Kit de Agujas Desatascadoras";
        private const string Ventilador = "Ventilador de Capa 5015";

        private readonly SeleccionarAccesorios_PO _seleccionarPO;
        private readonly CrearCompraAccesorios_PO _crearPO;
        private readonly DetalleCompraAccesorios_PO _detallePO;

        public UCCA_UIT(ITestOutputHelper output) : base(output)
        {
            _seleccionarPO = new SeleccionarAccesorios_PO(_driver, _output);
            _crearPO = new CrearCompraAccesorios_PO(_driver, _output);
            _detallePO = new DetalleCompraAccesorios_PO(_driver, _output);
        }

        // Precondición: el cliente ha iniciado sesión y abre Comprar accesorios en el menú (paso 1)
        private void Precondicion_IniciarSesionYAbrirComprarAccesorios()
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

            // Paso 1: el cliente selecciona Comprar accesorios en el menú
            AbrirComprarAccesorios(wait);
        }

        private void AbrirComprarAccesorios(WebDriverWait wait)
        {
            By enlaceMenu = By.Id("ComprarAccesoriosNavLink");

            // Si Blazor vuelve a pintar el menú mientras lo buscamos, lo intentamos de nuevo
            wait.Until(d =>
            {
                try
                {
                    var enlace = d.FindElement(enlaceMenu);
                    if (enlace.Displayed)
                        enlace.Click();
                    else
                        d.Navigate().GoToUrl(_URI + "compraraccesorios/seleccionaraccesorios");
                    return true;
                }
                catch (Exception e) when (e is NoSuchElementException || e is StaleElementReferenceException)
                {
                    return false;
                }
            });

            _seleccionarPO.EsperarPagina();
        }

        // Añade los accesorios al carrito (paso 3) y pulsa Finalizar compra (paso 4)
        private void FinalizarCompraCon(params (string nombre, int cantidad)[] accesorios)
        {
            foreach (var accesorio in accesorios)
                _seleccionarPO.AnadirAccesorio(accesorio.nombre, accesorio.cantidad);
            _seleccionarPO.PulsarFinalizarCompra();
            _crearPO.EsperarPagina();
        }

        // ---------- Esc-1: Compra realizada correctamente (FB) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCCA_1_CompraConTarjetaDeCredito()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirComprarAccesorios();
            FinalizarCompraCon((Boquilla, 2), (Alicates, 1));

            // Act
            _crearPO.RellenarDatos(Nombre, Apellidos, Direccion, Telefono, "Tarjeta de crédito");
            _crearPO.PulsarConfirmar();

            // Assert
            Assert.True(_detallePO.CheckCompraRealizada());
            Assert.True(_detallePO.CheckDato("NombreApellidos", "Peter Jackson"));
            Assert.True(_detallePO.CheckDato("DireccionEnvio", Direccion));
            Assert.True(_detallePO.CheckDato("NumeroTelefono", Telefono));
            Assert.True(_detallePO.CheckDato("MetodoPago", "Tarjeta de crédito"));
            Assert.True(_detallePO.CheckDato("PrecioTotal", "20,48 €"));
            Assert.True(_detallePO.CheckAccesoriosComprados(new List<string[]> {
                new[] { Boquilla, "Boquillas", "Ender 3, Prusa i3", "2", "5,99 €", "11,98 €" },
                new[] { Alicates, "Herramientas", "Universal", "1", "8,50 €", "8,50 €" }
            }));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCCA_2_CompraConBizum()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirComprarAccesorios();
            FinalizarCompraCon((Kit, 1));

            // Act
            _crearPO.RellenarDatos(Nombre, Apellidos, Direccion, Telefono, "Bizum");
            _crearPO.PulsarConfirmar();

            // Assert
            Assert.True(_detallePO.CheckCompraRealizada());
            Assert.True(_detallePO.CheckDato("NombreApellidos", "Peter Jackson"));
            Assert.True(_detallePO.CheckDato("MetodoPago", "Bizum"));
            Assert.True(_detallePO.CheckDato("PrecioTotal", "12,00 €"));
            Assert.True(_detallePO.CheckAccesoriosComprados(new List<string[]> {
                new[] { Kit, "Kits de limpieza", "Boquillas 0.4mm", "1", "12,00 €", "12,00 €" }
            }));
        }

        // ---------- Esc-2: No hay accesorios disponibles con stock (FB + FA 2.1) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCCA_3_NoHayAccesoriosDisponibles()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirComprarAccesorios();

            // Act
            _seleccionarPO.FiltrarAccesorios("zzz", "");

            // Assert
            Assert.True(_seleccionarPO.CheckNoHayAccesorios("No hay accesorios disponibles con stock."));
        }

        // ---------- Esc-3: Filtrar accesorios (FB + FA 2.2) ----------

        public static IEnumerable<object[]> DatosFiltros()
        {
            // UCCA_4: filtrar por nombre
            yield return new object[] { "UCCA_4", "Boquilla", "", new[] { Boquilla, "Boquillas", "Ender 3, Prusa i3" } };
            // UCCA_5: filtrar por categoría
            yield return new object[] { "UCCA_5", "", "Herramientas", new[] { Alicates, "Herramientas", "Universal" } };
            // UCCA_6: filtrar por nombre y categoría
            yield return new object[] { "UCCA_6", "Kit", "Kits de limpieza", new[] { Kit, "Kits de limpieza", "Boquillas 0.4mm" } };
        }

        [Theory]
        [MemberData(nameof(DatosFiltros))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCCA_4_5_6_FiltrarAccesorios(string idCaso, string nombre, string categoria, string[] filaEsperada)
        {
            _output.WriteLine($"Caso de prueba: {idCaso}");

            // Arrange
            Precondicion_IniciarSesionYAbrirComprarAccesorios();

            // Act
            _seleccionarPO.FiltrarAccesorios(nombre, categoria);

            // Assert
            Assert.True(_seleccionarPO.CheckListaAccesorios(new List<string[]> { filaEsperada }));
        }

        // ---------- Esc-4: Cantidad superior al stock disponible (FB + FA 3.1) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCCA_7_CantidadSuperiorAlStock()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirComprarAccesorios();

            // Act
            _seleccionarPO.AnadirAccesorio(BasePEI, 20);

            // Assert
            Assert.True(_seleccionarPO.CheckErrorCantidad($"Error! Solo hay 15 unidades disponibles de {BasePEI}."));
            Assert.True(_seleccionarPO.CheckCarritoVacio());
        }

        // ---------- Esc-5: Carrito de compra vacío (FB + FA 4) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCCA_8_CarritoVacioBotonFinalizarDesactivado()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirComprarAccesorios();

            // Act
            _seleccionarPO.AnadirAccesorio(Boquilla, 1);
            _seleccionarPO.QuitarAccesorio(Boquilla);

            // Assert
            Assert.True(_seleccionarPO.CheckCarritoVacio());
            Assert.True(_seleccionarPO.CheckPrecioTotal("0,00 €"));
            Assert.False(_seleccionarPO.BotonFinalizarHabilitado());
        }

        // ---------- Esc-6: Modificar las unidades de un accesorio (FB + FA 5) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCCA_9_ModificarUnidades()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirComprarAccesorios();
            FinalizarCompraCon((Boquilla, 1), (Alicates, 1));

            // Act
            _crearPO.CambiarCantidad(Boquilla, 3);

            // Assert
            Assert.True(_crearPO.CheckSubtotal(Boquilla, "17,97 €"));
            Assert.True(_crearPO.CheckPrecioTotal("26,47 €"));
        }

        // ---------- Esc-7: Datos obligatorios sin rellenar (FB + FA 7.1) ----------

        [Theory]
        [InlineData("UCCA_10", "", Apellidos, Direccion, Telefono, "Error! El nombre es obligatorio.")]
        [InlineData("UCCA_11", Nombre, "", Direccion, Telefono, "Error! Los apellidos son obligatorios.")]
        [InlineData("UCCA_12", Nombre, Apellidos, "", Telefono, "Error! La dirección de envío es obligatoria.")]
        [InlineData("UCCA_13", Nombre, Apellidos, Direccion, "", "Error! El número de teléfono es obligatorio.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCCA_10_11_12_13_DatosObligatoriosSinRellenar(string idCaso, string nombre, string apellidos,
            string direccion, string telefono, string errorEsperado)
        {
            _output.WriteLine($"Caso de prueba: {idCaso}");

            // Arrange
            Precondicion_IniciarSesionYAbrirComprarAccesorios();
            FinalizarCompraCon((Boquilla, 1));

            // Act
            _crearPO.RellenarDatos(nombre, apellidos, direccion, telefono, "Tarjeta de crédito");
            _crearPO.PulsarConfirmar();

            // Assert
            Assert.True(_crearPO.CheckError(errorEsperado));
        }

        // ---------- Esc-8: Modificar los accesorios seleccionados (FB + FA 7.2) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCCA_14_ModificarAccesoriosSinPerderDatos()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirComprarAccesorios();
            FinalizarCompraCon((Boquilla, 1));
            _crearPO.EscribirNombre(Nombre);

            // Act
            _crearPO.PulsarModificar();
            _seleccionarPO.EsperarPagina();
            FinalizarCompraCon((Alicates, 1));

            // Assert
            Assert.True(_crearPO.CheckAccesoriosSeleccionados(new List<string[]> {
                new[] { Boquilla, "Boquillas", "Ender 3, Prusa i3", "5,99 €" },
                new[] { Alicates, "Herramientas", "Universal", "8,50 €" }
            }));
            Assert.True(_crearPO.CheckNombre(Nombre));
            Assert.True(_crearPO.CheckPrecioTotal("14,49 €"));
        }

        // ---------- Esc-9: Ya no hay stock suficiente al pagar (FB + FA 7.3) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCCA_15_SinStockAlConfirmarLaCompra()
        {
            // Arrange: el cliente selecciona todas las unidades del ventilador (10) y rellena sus datos
            Precondicion_IniciarSesionYAbrirComprarAccesorios();
            FinalizarCompraCon((Ventilador, 10));
            _crearPO.RellenarDatos(Nombre, Apellidos, Direccion, Telefono, "Tarjeta de crédito");
            string primeraPestana = _driver.CurrentWindowHandle;

            // Mientras tanto, en otra pestaña se compran esas 10 unidades y el stock se agota
            _driver.SwitchTo().NewWindow(WindowType.Tab);
            _driver.Navigate().GoToUrl(_URI);
            AbrirComprarAccesorios(new WebDriverWait(_driver, TimeSpan.FromSeconds(30)));
            FinalizarCompraCon((Ventilador, 10));
            _crearPO.RellenarDatos(Nombre, Apellidos, Direccion, Telefono, "PayPal");
            _crearPO.PulsarConfirmar();
            Assert.True(_detallePO.CheckCompraRealizada());
            _driver.SwitchTo().Window(primeraPestana);

            // Act
            _crearPO.PulsarConfirmar();

            // Assert
            Assert.True(_crearPO.CheckError($"¡Error! No hay stock suficiente del accesorio '{Ventilador}'"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCCA_ExamenSprint3()
        {
            var expectedAccesorios = new List<string[]> {
                new[] { Boquilla, "Boquillas", "Ender 3, Prusa i3", "2", "5,99 €", "12,98 €" },
                new[] { Alicates, "Herramientas", "Universal", "1", "8,50 €", "8,50 €" },
            };
            Precondicion_IniciarSesionYAbrirComprarAccesorios();

            _seleccionarPO.FiltrarAccesorios("Boquilla", "");
            _seleccionarPO.AnadirAccesorio(Boquilla, 2);
            _seleccionarPO.FiltrarAccesorios("", "Herramientas");
            _seleccionarPO.AnadirAccesorio(Alicates, 1);

            _seleccionarPO.PulsarFinalizarCompra();

            _crearPO.PulsarModificar();
                        
            _seleccionarPO.QuitarAccesorio(Alicates);

            _seleccionarPO.PulsarFinalizarCompra();
            _crearPO.EsperarPagina();
            _crearPO.RellenarDatos(Nombre, Apellidos, Direccion, Telefono, "Bizum");
            _crearPO.PulsarConfirmar();  

            Assert.True(_detallePO.CheckCompraRealizada());
            Assert.True(_detallePO.CheckDato("NombreApellidos", "Peter Jackson"));
            Assert.True(_detallePO.CheckDato("DireccionEnvio", Direccion));
            Assert.True(_detallePO.CheckDato("NumeroTelefono", Telefono));
            Assert.True(_detallePO.CheckDato("MetodoPago", "Bizum"));
            Assert.True(_detallePO.CheckDato("PrecioTotal", "11,98 €"));

            Assert.True(_detallePO.CheckAccesoriosComprados(new List<string[]> {
                new[] { Boquilla, "Boquillas", "Ender 3, Prusa i3", "2", "5,99 €", "11,98 €" }
            }));

        }    


    }
}
