
namespace UniversityApp.Domain;

public class Grupo
{
    public string Codigo { get; set; } = string.Empty;
    public List<Estudiante> Estudiantes { get; } = new List<Estudiante>();

    public Estudiante? Buscar(string matricula) => Estudiantes.FirstOrDefault(e => e.Matricula == matricula);
}
