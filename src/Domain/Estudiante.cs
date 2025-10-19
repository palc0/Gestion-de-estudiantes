
namespace UniversityApp.Domain;

public abstract class Estudiante
{
    public string Matricula { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public TipoEstudiante Tipo { get; protected set; }

    // Almacén de notas en memoria
    public List<RegistroNota> Notas { get; } = new List<RegistroNota>();

    // Polimorfismo: cada tipo de estudiante calcula su nota de forma diferente
    public abstract double CalcularNotaFinal();

    public virtual double PromedioExamenes()
        => Notas.Where(n => n.Tipo == TipoNota.Examen).Select(n => n.Valor).DefaultIfEmpty(0).Average();

    public virtual double PromedioPracticas()
        => Notas.Where(n => n.Tipo == TipoNota.Practica).Select(n => n.Valor).DefaultIfEmpty(0).Average();
}
