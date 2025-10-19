
namespace UniversityApp.Domain;

public class Asignatura
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public List<Grupo> Grupos { get; } = new List<Grupo>();

    public Grupo? BuscarGrupo(string codigo) => Grupos.FirstOrDefault(g => g.Codigo == codigo);
}
