
namespace UniversityApp.Domain;

public class EstudianteDistancia : Estudiante
{
    public EstudianteDistancia()
    {
        Tipo = TipoEstudiante.Distancia;
    }

    // Peso: Exámenes 60%, Prácticas 40% (ejemplo distinto al presencial para demostrar polimorfismo)
    public override double CalcularNotaFinal()
    {
        var ex = PromedioExamenes();
        var pr = PromedioPracticas();
        return Math.Round(ex * 0.60 + pr * 0.40, 2);
    }
}
