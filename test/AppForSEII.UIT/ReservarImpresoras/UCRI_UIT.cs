using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ReservarImpresoras
{
    // Pruebas funcionales del caso de uso Reservar impresoras 3D
    // Los identificadores UCRI_X corresponden al documento "Casos de Prueba - Reservar impresoras 3D"
    public class UCRI_UIT : UC_UIT
    {
        private const string Email = "peter@uclm.es";
        private const string Password = "OtherPass12$";

        private const string Nombre = "Peter";
        private const string Apellidos = "Jackson";
        private const string Direccion = "Campus Universitario s/n, Albacete";

        // Impresoras del SeedData (nombre, modelo, tipo)
        private const string Prusa = "Prusa i3 MK3S+";
        private const string Elegoo = "Elegoo Mars 4";

        private readonly string[] _filaPrusa = { Prusa, "MK3S+", "Filamento" };
        private readonly string[] _filaElegoo = { Elegoo, "Ultra 9K", "Resina" };

        private readonly SeleccionarImpresoras_PO _seleccionarPO;
        private readonly CrearReservaImpresoras_PO _crearPO;
        private readonly DetalleReservaImpresoras_PO _detallePO;

        public UCRI_UIT(ITestOutputHelper output) : base(output)
        {
            _seleccionarPO = new SeleccionarImpresoras_PO(_driver, _output);
            _crearPO = new CrearReservaImpresoras_PO(_driver, _output);
            _detallePO = new DetalleReservaImpresoras_PO(_driver, _output);
        }

        // Precondición: el cliente ha iniciado sesión
        private void IniciarSesion()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            // Se reintenta una vez: en ejecuciones largas la Web puede tardar en responder al login
            for (int intento = 1; intento <= 2; intento++)
            {
                _driver.Navigate().GoToUrl(_URI + "Account/Login");
                wait.Until(d => d.FindElements(By.Id("Input.Email")).Count > 0);
                var email = _driver.FindElement(By.Id("Input.Email"));
                email.Clear();
                email.SendKeys(Email);
                var password = _driver.FindElement(By.Id("Input.Password"));
                password.Clear();
                password.SendKeys(Password);
                _driver.FindElement(By.CssSelector("form button[type='submit'].btn-primary")).Click();

                // Esperamos a salir de la página de login (si no sale, el usuario o la contraseña no son válidos)
                try
                {
                    wait.Until(d => !d.Url.Contains("Account/Login", StringComparison.OrdinalIgnoreCase));
                    _output.WriteLine($"Sesión iniciada. URL actual: {_driver.Url}");
                    return;
                }
                catch (WebDriverTimeoutException) when (intento == 1)
                {
                    _output.WriteLine("El login no se completó a tiempo; se reintenta una vez.");
                }
            }

            throw new WebDriverTimeoutException("No se ha podido iniciar sesión tras dos intentos.");
        }

        private void AbrirSeleccionarImpresoras(WebDriverWait wait)
        {
            By enlaceMenu = By.Id("ReservarImpresorasNavLink");

            // Si Blazor vuelve a pintar el menú mientras lo buscamos, lo intentamos de nuevo
            wait.Until(d =>
            {
                try
                {
                    var enlace = d.FindElement(enlaceMenu);
                    if (enlace.Displayed)
                        enlace.Click();
                    else
                        d.Navigate().GoToUrl(_URI + "reservar/seleccionarimpresoras");
                    return true;
                }
                catch (Exception e) when (e is NoSuchElementException || e is StaleElementReferenceException)
                {
                    return false;
                }
            });

            // En el arranque en frío el primer clic puede perderse mientras Blazor termina de hidratar el menú
            try
            {
                new WebDriverWait(_driver, TimeSpan.FromSeconds(10))
                    .Until(d => d.Url.Contains("reservar/seleccionarimpresoras", StringComparison.OrdinalIgnoreCase));
            }
            catch (WebDriverTimeoutException)
            {
                _driver.Navigate().GoToUrl(_URI + "reservar/seleccionarimpresoras");
            }

            _seleccionarPO.EsperarPagina();
        }

        // Precondición: el cliente ha iniciado sesión y abre Reservar Impresoras 3D en el menú (paso 1)
        private void Precondicion_IniciarSesionYAbrirSeleccionarImpresoras()
        {
            IniciarSesion();
            AbrirSeleccionarImpresoras(new WebDriverWait(_driver, TimeSpan.FromSeconds(30)));
        }

        // Precondición: el cliente ha iniciado sesión y abre directamente la confirmación de la reserva
        private void Precondicion_IniciarSesionYIrACrearReserva()
        {
            IniciarSesion();
            _driver.Navigate().GoToUrl(_URI + "reservar/crearreserva");
            _crearPO.EsperarPagina();
        }

        // Añade impresoras al carrito y pasa a la página de confirmación (pasos 3 y 4)
        private void IrACrearReservaCon(params string[] impresoras)
        {
            Precondicion_IniciarSesionYAbrirSeleccionarImpresoras();
            foreach (var impresora in impresoras)
                _seleccionarPO.AnadirImpresora(impresora);
            _seleccionarPO.PulsarReservar();
            _crearPO.EsperarPagina();
        }

        // Rellena los datos de la reserva, confirma y espera al detalle (pasos 5, 6 y 7)
        private void CrearReservaYEsperarDetalle(string nombre, string apellidos, string direccion, string metodoPago)
        {
            _crearPO.RellenarDatos(nombre, apellidos, direccion, metodoPago);
            _crearPO.PulsarConfirmar();
            _detallePO.EsperarPagina();
        }

        // ---------- Esc-1: Reserva realizada correctamente (FB) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCRI_7_ReservarConTarjetaDeCredito()
        {
            // Arrange
            IrACrearReservaCon(Prusa, Elegoo);
            Assert.True(_crearPO.CheckPrecioTotal("40,50 €"));

            // Act: el cliente rellena los datos y confirma la reserva (pasos 5 y 6)
            CrearReservaYEsperarDetalle(Nombre, Apellidos, Direccion, "Tarjeta de crédito");

            // Assert: detalle de la reserva creada (paso 7)
            Assert.True(_detallePO.CheckReservaRealizada());
            Assert.True(_detallePO.CheckDato("NombreApellidos", "Peter Jackson"));
            Assert.True(_detallePO.CheckDato("DireccionFacturacion", Direccion));
            Assert.True(_detallePO.CheckFechaReserva());
            Assert.True(_detallePO.CheckDato("MetodoPago", "Tarjeta de crédito"));
            Assert.True(_detallePO.CheckDato("PrecioTotal", "40,50 €"));
            Assert.True(_detallePO.CheckLineasReservadas(new List<string[]> { _filaPrusa, _filaElegoo }));
            Assert.True(_detallePO.CheckPrecioTotalTabla("40,50 €"));
        }

        // ---------- Esc-2: No hay impresoras disponibles (FB + FA 2.1) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCRI_1_NoHayImpresorasDisponibles()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirSeleccionarImpresoras();

            // Act
            _seleccionarPO.FiltrarImpresoras("zzz", "");

            // Assert
            Assert.True(_seleccionarPO.CheckNoHayImpresoras("No hay impresoras disponibles con los criterios seleccionados."));
        }

        // ---------- Esc-3: Filtrar impresoras (FB + FA 2.2) ----------

        public static IEnumerable<object[]> DatosFiltros()
        {
            // UCRI_2: filtrar por nombre
            yield return new object[] { "UCRI_2", "Prusa", "", new[] { "Prusa i3 MK3S+", "MK3S+", "Filamento" } };
            // UCRI_3: filtrar por tipo
            yield return new object[] { "UCRI_3", "", "Resina", new[] { "Elegoo Mars 4", "Ultra 9K", "Resina" } };
            // UCRI_4: filtrar por nombre y tipo
            yield return new object[] { "UCRI_4", "Elegoo", "Resina", new[] { "Elegoo Mars 4", "Ultra 9K", "Resina" } };
        }

        [Theory]
        [MemberData(nameof(DatosFiltros))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCRI_2_3_4_FiltrarImpresoras(string idCaso, string nombre, string tipo, string[] filaEsperada)
        {
            _output.WriteLine($"Caso de prueba: {idCaso}");

            // Arrange
            Precondicion_IniciarSesionYAbrirSeleccionarImpresoras();

            // Act
            _seleccionarPO.FiltrarImpresoras(nombre, tipo);

            // Assert
            Assert.True(_seleccionarPO.CheckListaImpresoras(new List<string[]> { filaEsperada }));
        }

        // ---------- Esc-4: Carrito de reserva vacío (FB + FA 5) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCRI_5_CarritoVacioBotonReservarDesactivado()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirSeleccionarImpresoras();

            // Act
            _seleccionarPO.AnadirImpresora(Prusa);
            _seleccionarPO.QuitarImpresora(Prusa);

            // Assert
            Assert.True(_seleccionarPO.CheckCarritoVacio());
            Assert.True(_seleccionarPO.CheckPrecioTotal("0,00 €"));
            Assert.False(_seleccionarPO.BotonReservarHabilitado());
        }

        // ---------- Esc-5: Cambiar el tiempo de reserva (FB + FA 7.3) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCRI_6_CambiarTiempoDeReservaRecalculaSubtotalYTotal()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirSeleccionarImpresoras();
            _seleccionarPO.AnadirImpresora(Prusa);
            _seleccionarPO.AnadirImpresora(Elegoo);
            Assert.True(_seleccionarPO.CheckPrecioTotal("40,50 €"));

            // Act: el cliente cambia el tiempo de reserva de la impresora Prusa a 2 horas
            _seleccionarPO.CambiarTiempoReserva(Prusa, "2 horas");

            // Assert
            Assert.True(_seleccionarPO.CheckSubtotal(Prusa, "30,00 €"));
            Assert.True(_seleccionarPO.CheckSubtotal(Elegoo, "25,50 €"));
            Assert.True(_seleccionarPO.CheckPrecioTotal("55,50 €"));

            // Act: el cliente cambia el tiempo de reserva de la impresora Prusa a 1 día
            _seleccionarPO.CambiarTiempoReserva(Prusa, "1 día");

            // Assert
            Assert.True(_seleccionarPO.CheckSubtotal(Prusa, "360,00 €"));
            Assert.True(_seleccionarPO.CheckSubtotal(Elegoo, "25,50 €"));
            Assert.True(_seleccionarPO.CheckPrecioTotal("385,50 €"));
        }

        // ---------- Esc-6: Datos obligatorios sin rellenar (FB + FA 7.1) ----------

        [Theory]
        [InlineData("UCRI_8", "", "Jackson", Direccion, "Error! El nombre es obligatorio")]
        [InlineData("UCRI_9", "Peter", "", Direccion, "Error! Los apellidos son obligatorios")]
        [InlineData("UCRI_10", "Peter", "Jackson", "", "Error! La dirección de facturación es obligatoria")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCRI_8_9_10_DatosObligatoriosSinRellenar(string idCaso, string nombre, string apellidos, string direccion, string errorEsperado)
        {
            _output.WriteLine($"Caso de prueba: {idCaso}");

            // Arrange
            IrACrearReservaCon(Prusa);

            // Act
            _crearPO.RellenarDatos(nombre, apellidos, direccion, "Tarjeta de crédito");
            _crearPO.PulsarConfirmar();

            // Assert
            Assert.True(_crearPO.CheckError(errorEsperado));
        }

        // ---------- Esc-7: Reserva con otro método de pago (variante del FB) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCRI_11_ReservarConPayPal()
        {
            // Arrange
            IrACrearReservaCon(Prusa);

            // Act
            CrearReservaYEsperarDetalle(Nombre, Apellidos, Direccion, "PayPal");

            // Assert
            Assert.True(_detallePO.CheckReservaRealizada());
            Assert.True(_detallePO.CheckDato("MetodoPago", "PayPal"));
            Assert.True(_detallePO.CheckDato("PrecioTotal", "15,00 €"));
        }

        // ---------- Esc-8: Modificar impresoras seleccionadas (FB + FA 7.2) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCRI_12_ModificarImpresorasSinPerderDatos()
        {
            // Arrange
            IrACrearReservaCon(Prusa);
            _crearPO.EscribirNombre(Nombre);

            // Act: vuelve a la selección y añade otra impresora
            _crearPO.PulsarModificar();
            _seleccionarPO.EsperarPagina();
            _seleccionarPO.AnadirImpresora(Elegoo);
            _seleccionarPO.PulsarReservar();
            _crearPO.EsperarPagina();

            // Assert: las impresoras y los datos introducidos se conservan
            Assert.True(_crearPO.CheckImpresorasSeleccionadas(new List<string[]> { _filaPrusa, _filaElegoo }));
            Assert.True(_crearPO.CheckNombre(Nombre));
            Assert.True(_crearPO.CheckPrecioTotal("40,50 €"));
        }

        // ---------- Esc-9: Carrito de reserva vacío en la confirmación (FB + FA 5) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCRI_13_CarritoVacioEnConfirmacion()
        {
            // Arrange: se accede a la confirmación sin haber seleccionado impresoras
            Precondicion_IniciarSesionYIrACrearReserva();

            // Assert
            Assert.True(_crearPO.CheckCarritoVacio());

            // Act: el cliente vuelve a la selección de impresoras
            _crearPO.PulsarSeleccionarImpresoras();
            _seleccionarPO.EsperarPagina();

            // Assert
            Assert.True(_driver.Url.Contains("reservar/seleccionarimpresoras"));
        }

        // ---------- Esc-10: Cambiar el tiempo de reserva en la confirmación (FB + FA 7.3) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCRI_14_CambiarTiempoEnConfirmacionRecalculaSubtotalYTotal()
        {
            // Arrange
            IrACrearReservaCon(Prusa, Elegoo);
            Assert.True(_crearPO.CheckPrecioTotal("40,50 €"));

            // Act
            _crearPO.CambiarTiempoReserva(Prusa, "2 horas");

            // Assert
            Assert.True(_crearPO.CheckSubtotal(Prusa, "30,00 €"));
            Assert.True(_crearPO.CheckPrecioTotal("55,50 €"));
        }

        // ---------- Esc-11: Error devuelto por la API ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCRI_15_ErrorDeLaAPIDireccionFueraDeAlbacete()
        {
            // Arrange
            IrACrearReservaCon(Prusa);

            // Act: la API solo admite direcciones de facturación de Albacete
            _crearPO.RellenarDatos(Nombre, Apellidos, "Calle Mayor 1, Madrid", "Tarjeta de crédito");
            _crearPO.PulsarConfirmar();

            // Assert
            Assert.True(_crearPO.CheckError("Solo se admiten reservas con dirección de facturación en Albacete"));
        }

        // ---------- Esc-12: Consulta del detalle de la reserva ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCRI_16_DetalleDeReservaInexistente()
        {
            // Arrange
            IniciarSesion();

            // Act: se consulta una reserva que no existe
            _driver.Navigate().GoToUrl(_URI + "reservar/detallereserva?ReservaID=999999");
            _detallePO.EsperarPagina();

            // Assert
            Assert.True(_detallePO.CheckError("No existe ninguna reserva"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCRI_17_VolverASeleccionDesdeDetalle()
        {
            // Arrange
            IrACrearReservaCon(Prusa);
            CrearReservaYEsperarDetalle(Nombre, Apellidos, Direccion, "Tarjeta de crédito");
            Assert.True(_detallePO.CheckReservaRealizada());

            // Act
            _detallePO.PulsarVolver();
            _seleccionarPO.EsperarPagina();

            // Assert
            Assert.True(_driver.Url.Contains("reservar/seleccionarimpresoras"));
            Assert.True(_seleccionarPO.CheckListaImpresoras(new List<string[]> { _filaElegoo, _filaPrusa }));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCRI_18_FlujoExamen()
        {
            Precondicion_IniciarSesionYAbrirSeleccionarImpresoras();

            _seleccionarPO.FiltrarImpresoras("", "Resina");

            _seleccionarPO.AnadirImpresora(Elegoo);

            _seleccionarPO.FiltrarImpresoras(Prusa, "");

            _seleccionarPO.AnadirImpresora(Prusa);

            _seleccionarPO.PulsarReservar();
            _crearPO.EsperarPagina();

            _crearPO.PulsarModificar();
            _seleccionarPO.EsperarPagina();

            _seleccionarPO.QuitarImpresora(Elegoo);

            IrACrearReservaCon(Prusa);
            Assert.True(_crearPO.CheckPrecioTotal("15,00 €"));

            CrearReservaYEsperarDetalle(Nombre, Apellidos, Direccion, "Tarjeta de crédito");

            Assert.True(_detallePO.CheckReservaRealizada());
            Assert.True(_detallePO.CheckDato("NombreApellidos", "Peter Jackson"));
            Assert.True(_detallePO.CheckDato("DireccionFacturacion", Direccion));
            Assert.True(_detallePO.CheckFechaReserva());
            Assert.True(_detallePO.CheckDato("MetodoPago", "Tarjeta de crédito"));
            Assert.True(_detallePO.CheckDato("PrecioTotal", "15,00 €"));
            Assert.True(_detallePO.CheckLineasReservadas(new List<string[]> { _filaPrusa}));
            Assert.True(_detallePO.CheckPrecioTotalTabla("15,00 €"));
        
        }
    }
    }

