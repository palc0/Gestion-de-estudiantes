
namespace UniversityApp.Domain;

public class Docente
{
    public string Nombre { get; set; } = "Docente";
    public List<Asignatura> Asignaturas { get; } = new List<Asignatura>();

    public Asignatura? BuscarAsignatura(string codigo) => Asignaturas.FirstOrDefault(a => a.Codigo == codigo);
}
