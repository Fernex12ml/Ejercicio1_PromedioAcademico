using System.Globalization;
using System.Windows.Input;
using PromedioAcademico.Models;

namespace PromedioAcademico.ViewModels;

public class PromedioViewModel : BaseViewModel
{
    private string _calificacion1 = string.Empty;
    private string _calificacion2 = string.Empty;
    private string _calificacion3 = string.Empty;
    private string _promedio = "--";
    private string _nivel = "--";
    private string _mensaje = string.Empty;
    private bool _hasError;

    public PromedioViewModel()
    {
        CalcularCommand = new Command(Calcular);
    }

    public string Calificacion1
    {
        get => _calificacion1;
        set => SetProperty(ref _calificacion1, value);
    }

    public string Calificacion2
    {
        get => _calificacion2;
        set => SetProperty(ref _calificacion2, value);
    }

    public string Calificacion3
    {
        get => _calificacion3;
        set => SetProperty(ref _calificacion3, value);
    }

    public string Promedio
    {
        get => _promedio;
        private set => SetProperty(ref _promedio, value);
    }

    public string Nivel
    {
        get => _nivel;
        private set => SetProperty(ref _nivel, value);
    }

    public string Mensaje
    {
        get => _mensaje;
        private set => SetProperty(ref _mensaje, value);
    }

    public bool HasError
    {
        get => _hasError;
        private set => SetProperty(ref _hasError, value);
    }

    public ICommand CalcularCommand { get; }

    private void Calcular()
    {
        // Se limpian primero los resultados para nunca mostrar uno anterior si hay error.
        Promedio = "--";
        Nivel = "--";
        Mensaje = string.Empty;
        HasError = false;

        if (!TryParseDecimal(Calificacion1, out decimal c1) ||
            !TryParseDecimal(Calificacion2, out decimal c2) ||
            !TryParseDecimal(Calificacion3, out decimal c3))
        {
            MostrarError("Ingresa una calificación numérica en los tres campos.");
            return;
        }

        if (c1 < 0m || c1 > 10m || c2 < 0m || c2 > 10m || c3 < 0m || c3 > 10m)
        {
            MostrarError("Las calificaciones deben estar entre 0 y 10.");
            return;
        }

        var datos = new Calificaciones
        {
            Calificacion1 = c1,
            Calificacion2 = c2,
            Calificacion3 = c3
        };

        decimal resultado = datos.CalcularPromedio();

        // La categoría se decide con el promedio completo, sin redondear.
        Nivel = resultado < 7m ? "No acreditado"
            : resultado < 8m ? "Suficiente"
            : resultado < 9m ? "Bueno"
            : "Excelente";

        Promedio = resultado.ToString("F2", CultureInfo.InvariantCulture);
    }

    private static bool TryParseDecimal(string texto, out decimal valor)
    {
        return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out valor)
            || decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out valor);
    }

    private void MostrarError(string mensaje)
    {
        Mensaje = mensaje;
        HasError = true;
    }
}
