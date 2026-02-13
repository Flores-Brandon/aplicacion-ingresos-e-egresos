using aplicacion_ingresos_e_egresos.Models;

namespace aplicacion_ingresos_e_egresos
{
    public partial class MainPage : ContentPage
    {
        private readonly DatabaseService _dbService;

        public MainPage(DatabaseService dbService)
        {
            InitializeComponent();
            _dbService = dbService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await CargarDatos();
        }

        private async Task CargarDatos()
        {
            var transacciones = await _dbService.GetTransaccionesAsync();
            listaTransacciones.ItemsSource = transacciones;

            double totalIngresos = 0;
            double totalEgresos = 0;

            foreach (var t in transacciones)
            {
                if (t.Monto >= 0)
                    totalIngresos += t.Monto;
                else
                    totalEgresos += Math.Abs(t.Monto);
            }

            double saldoTotal = totalIngresos - totalEgresos;
            lblSaldo.Text = saldoTotal.ToString("C");

            // 1. Color del círculo según saldo
            if (saldoTotal >= 0)
            {
                lblSaldo.TextColor = Colors.Black;
                circleBorder.Stroke = Color.FromArgb("#4CAF50");
            }
            else
            {
                lblSaldo.TextColor = Color.FromArgb("#F44336");
                circleBorder.Stroke = Color.FromArgb("#F44336");
            }

            if (totalIngresos > 0)
            {
                double porcentajeGasto = totalEgresos / totalIngresos;
                if (porcentajeGasto > 1) porcentajeGasto = 1;

                double porcentajeDisponible = 1 - porcentajeGasto;

                lblPorcentaje.Text = $"{(porcentajeGasto * 100):F0}% gastado";

                // SOLUCIÓN: Reasignamos las definiciones de columna completamente
                gridBarra.ColumnDefinitions = new ColumnDefinitionCollection
                {
                    new ColumnDefinition { Width = new GridLength(porcentajeGasto, GridUnitType.Star) },
                    new ColumnDefinition { Width = new GridLength(porcentajeDisponible, GridUnitType.Star) }
                };
            }
            else
            {
                lblPorcentaje.Text = "0%";
                gridBarra.ColumnDefinitions = new ColumnDefinitionCollection
                {
                    new ColumnDefinition { Width = new GridLength(0, GridUnitType.Star) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }
                };
            }
        }

        // --- BOTÓN ACORDEÓN (DESPLEGABLE) ---
        private void OnVerHistorialClicked(object sender, EventArgs e)
        {
            listaTransacciones.IsVisible = !listaTransacciones.IsVisible;

            if (listaTransacciones.IsVisible)
                btnVerHistorial.Text = "Ocultar Movimientos ▲";
            else
                btnVerHistorial.Text = "Ver Movimientos Recientes ▼";
        }

        // --- NAVEGACIÓN ---
        private async void OnIngresoClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new NuevoMovimientoPage(_dbService, "Ingreso"));
        }

        private async void OnEgresoClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new NuevoMovimientoPage(_dbService, "Egreso"));
        }

        private async void OnDeshacerClicked(object sender, EventArgs e)
        {
            // 1. Preguntar al usuario para confirmar (Seguridad)
            bool respuesta = await DisplayAlert("Deshacer", "¿Quieres eliminar el último movimiento registrado?", "Sí, borrar", "Cancelar");

            if (respuesta)
            {
                // 2. Llamar al servicio para borrar
                bool exito = await _dbService.BorrarUltimaTransaccionAsync();

                if (exito)
                {
                    await DisplayAlert("Listo", "Se eliminó el último movimiento", "OK");

                    // 3. ¡IMPORTANTE! Recargar los datos para que se actualice el saldo y la gráfica
                    await CargarDatos();
                }
                else
                {
                    await DisplayAlert("Error", "No hay movimientos para borrar", "OK");
                }
            }
        }
    }
}