
namespace UniversityApp.Domain;

public class RegistroNota
{
    public TipoNota Tipo { get; set; }
    public double Valor { get; set; } // 0-100
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
}
