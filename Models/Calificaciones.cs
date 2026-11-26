namespace PromedioAcademico.Models;

// El Model guarda las tres calificaciones y realiza el cálculo del promedio.
public class Calificaciones
{
    public decimal Calificacion1 { get; set; }
    public decimal Calificacion2 { get; set; }
    public decimal Calificacion3 { get; set; }

    public decimal CalcularPromedio()
    {
        return (Calificacion1 + Calificacion2 + Calificacion3) / 3m;
    }
}
