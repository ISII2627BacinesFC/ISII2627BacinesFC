using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ReservarImpresoras
{
    // Pruebas funcionales de la página Seleccionar impresoras 3D del caso de uso Reservar impresoras 3D
    // Los identificadores UCRI_X corresponden al documento "Casos de Prueba - Reservar impresoras 3D"
    public class UCRI_UIT : UC_UIT
    {
        private const string Email = "peter@uclm.es";
        private const string Password = "OtherPass12$";

        // Impresoras del SeedData (nombre, modelo, tipo)
        private const string Prusa = "Prusa i3 MK3S+";
        private const string Elegoo = "Elegoo Mars 4";

        private readonly string[] _filaPrusa = { Prusa, "MK3S+", "Filamento" };
        private readonly string[] _filaElegoo = { Elegoo, "Ultra 9K", "Resina" };

        private readonly SeleccionarImpresoras_PO _seleccionarPO;
        private readonly CrearReservaImpresoras_PO _crearPO;

        public UCRI_UIT(ITestOutputHelper output) : base(output)
        {
            _seleccionarPO = new SeleccionarImpresoras_PO(_driver, _output);
            _crearPO = new CrearReservaImpresoras_PO(_driver, _output);
        }

        // Precondición: el cliente ha iniciado sesión y abre Reservar Impresoras 3D en el menú (paso 1)
        private void Precondicion_IniciarSesionYAbrirSeleccionarImpresoras()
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

            // Paso 1: el cliente selecciona Reservar Impresoras 3D en el menú
            AbrirSeleccionarImpresoras(wait);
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

            _seleccionarPO.EsperarPagina();
        }

        // ---------- Esc-1: Selección de impresoras y paso a confirmar la reserva (FB) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCRI_1_SeleccionarImpresorasYContinuarConLaReserva()
        {
            // Arrange
            Precondicion_IniciarSesionYAbrirSeleccionarImpresoras();

            // La lista muestra todas las impresoras disponibles ordenadas por nombre (paso 2)
            Assert.True(_seleccionarPO.CheckListaImpresoras(new List<string[]> { _filaElegoo, _filaPrusa }));

            // Act: el cliente añade dos impresoras al carrito (paso 3)
            _seleccionarPO.AnadirImpresora(Prusa);
            _seleccionarPO.AnadirImpresora(Elegoo);

            // Assert: carrito de reserva, subtotales y precio total
            Assert.True(_seleccionarPO.CheckImpresoraEnCarrito(Prusa));
            Assert.True(_seleccionarPO.CheckImpresoraEnCarrito(Elegoo));
            Assert.True(_seleccionarPO.CheckSubtotal(Prusa, "15,00 €"));
            Assert.True(_seleccionarPO.CheckSubtotal(Elegoo, "25,50 €"));
            Assert.True(_seleccionarPO.CheckPrecioTotal("40,50 €"));
            Assert.True(_seleccionarPO.BotonReservarHabilitado());
            Assert.False(_seleccionarPO.BotonAnadirHabilitado(Prusa));

            // Act: el cliente pulsa Reservar impresoras (paso 4)
            _seleccionarPO.PulsarReservar();
            _crearPO.EsperarPagina();

            // Assert: la reserva continúa con las impresoras y el precio seleccionados
            Assert.True(_crearPO.CheckImpresorasSeleccionadas(new List<string[]> { _filaPrusa, _filaElegoo }));
            Assert.True(_crearPO.CheckPrecioTotal("40,50 €"));
        }

        // ---------- Esc-2: No hay impresoras disponibles (FB + FA 2.1) ----------

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCRI_2_NoHayImpresorasDisponibles()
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
            // UCRI_3: filtrar por nombre
            yield return new object[] { "UCRI_3", "Prusa", "", new[] { "Prusa i3 MK3S+", "MK3S+", "Filamento" } };
            // UCRI_4: filtrar por tipo
            yield return new object[] { "UCRI_4", "", "Resina", new[] { "Elegoo Mars 4", "Ultra 9K", "Resina" } };
            // UCRI_5: filtrar por nombre y tipo
            yield return new object[] { "UCRI_5", "Elegoo", "Resina", new[] { "Elegoo Mars 4", "Ultra 9K", "Resina" } };
        }

        [Theory]
        [MemberData(nameof(DatosFiltros))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UCRI_3_4_5_FiltrarImpresoras(string idCaso, string nombre, string tipo, string[] filaEsperada)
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
        public void UCRI_6_CarritoVacioBotonReservarDesactivado()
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
        public void UCRI_7_CambiarTiempoDeReservaRecalculaSubtotalYTotal()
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
    }
}
