using aplicacion_ingresos_e_egresos.Models;

namespace aplicacion_ingresos_e_egresos;

public partial class NuevoMovimientoPage : ContentPage
{
    private readonly DatabaseService _dbService;
    private string _tipoSeleccionado; // Guardamos si es "Ingreso" o "Egreso"

    public NuevoMovimientoPage(DatabaseService dbService, string tipo)
    {
        InitializeComponent();
        _dbService = dbService;
        _tipoSeleccionado = tipo;

        // Personalizamos la interfaz según la elección del usuario
        lblTitulo.Text = $"Registrar {tipo}";
        btnGuardar.Text = $"Guardar {tipo}";

        // Ponemos el botón de color según el tipo
        btnGuardar.BackgroundColor = tipo == "Ingreso" ? Color.FromArgb("#4CAF50") : Color.FromArgb("#F44336");
    }

    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        // Validar campos
        if (string.IsNullOrWhiteSpace(txtConcepto.Text) || string.IsNullOrWhiteSpace(txtMonto.Text))
        {
            await DisplayAlert("Error", "Debes ingresar concepto y monto", "OK");
            return;
        }

        if (double.TryParse(txtMonto.Text, out double monto))
        {
            // LÓGICA CLAVE: Si es egreso, convertimos el número a negativo para que reste del saldo
            if (_tipoSeleccionado == "Egreso")
            {
                monto = -Math.Abs(monto);
            }

            var nuevaTransaccion = new Transaccion
            {
                Concepto = txtConcepto.Text,
                Monto = monto,
                Fecha = DateTime.Now
            };

            await _dbService.SaveTransaccionAsync(nuevaTransaccion);

            // Regresar a la pantalla principal
            await Navigation.PopAsync();
        }
        else
        {
            await DisplayAlert("Error", "Monto no válido", "OK");
        }
    }
}

