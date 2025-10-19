
namespace UniversityApp.Domain;

public class EstudiantePresencial : Estudiante
{
    public EstudiantePresencial()
    {
        Tipo = TipoEstudiante.Presencial;
    }

    // Peso: Exámenes 70%, Prácticas 30%
    public override double CalcularNotaFinal()
    {
        var ex = PromedioExamenes();
        var pr = PromedioPracticas();
        return Math.Round(ex * 0.70 + pr * 0.30, 2);
    }
}
