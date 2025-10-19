
using UniversityApp.Domain;

namespace UniversityApp.Services;

public class UniversidadService
{
    private readonly Docente _docente = new Docente { Nombre = "Docente Predeterminado" };

    public OperationResult CrearAsignatura(string codigo, string nombre)
    {
        if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nombre))
            return OperationResult.Fail("Código y nombre de asignatura son requeridos.");
        if (_docente.Asignaturas.Any(a => a.Codigo == codigo))
            return OperationResult.Fail("Ya existe una asignatura con ese código.");

        var asig = new Asignatura { Codigo = codigo, Nombre = nombre };
        _docente.Asignaturas.Add(asig);
        return OperationResult.Ok(asig, $"Asignatura {codigo} creada.");
    }

    public OperationResult CrearGrupo(string codigoAsignatura, string codigoGrupo)
    {
        var asig = _docente.BuscarAsignatura(codigoAsignatura);
        if (asig is null) return OperationResult.Fail("Asignatura no encontrada.");

        if (asig.Grupos.Any(g => g.Codigo == codigoGrupo))
            return OperationResult.Fail("Ya existe un grupo con ese código en la asignatura.");

        var grupo = new Grupo { Codigo = codigoGrupo };
        asig.Grupos.Add(grupo);
        return OperationResult.Ok(grupo, $"Grupo {codigoGrupo} creado en {codigoAsignatura}.");
    }

    public OperationResult AgregarEstudiante(string codAsig, string codGrupo, string matricula, string nombre, TipoEstudiante tipo)
    {
        var asig = _docente.BuscarAsignatura(codAsig);
        if (asig is null) return OperationResult.Fail("Asignatura no encontrada.");
        var grupo = asig.BuscarGrupo(codGrupo);
        if (grupo is null) return OperationResult.Fail("Grupo no encontrado.");

        if (grupo.Estudiantes.Any(e => e.Matricula == matricula))
            return OperationResult.Fail("Ya existe un estudiante con esa matrícula en el grupo.");

        Estudiante est = tipo == TipoEstudiante.Distancia ? new EstudianteDistancia() : new EstudiantePresencial();
        est.Matricula = matricula;
        est.Nombre = nombre;

        grupo.Estudiantes.Add(est);
        return OperationResult.Ok(est, $"Estudiante {nombre} agregado.");
    }

    public OperationResult RegistrarCalificacion(string codAsig, string codGrupo, string matricula, TipoNota tipo, double valor)
    {
        if (valor < 0 || valor > 100) return OperationResult.Fail("La calificación debe estar en el rango 0-100.");

        var est = GetEstudiante(codAsig, codGrupo, matricula);
        if (est is null) return OperationResult.Fail("Estudiante no encontrado.");

        est.Notas.Add(new RegistroNota { Tipo = tipo, Valor = valor, Fecha = DateTime.UtcNow });
        return OperationResult.Ok(null, "Calificación registrada.");
    }

    public OperationResult ObtenerListadoCalificaciones(string codAsig, string codGrupo)
    {
        var grupo = GetGrupo(codAsig, codGrupo);
        if (grupo is null) return OperationResult.Fail("Grupo no encontrado.");

        var listado = grupo.Estudiantes
            .Select(e => new ListadoCalificacionItem
            {
                Matricula = e.Matricula,
                Nombre = e.Nombre,
                Tipo = e.Tipo.ToString(),
                Examenes = e.PromedioExamenes(),
                Practicas = e.PromedioPracticas(),
                NotaFinal = e.CalcularNotaFinal()
            })
            .OrderBy(i => i.Matricula)
            .ToList();

        return OperationResult.Ok(listado, "Listado generado.");
    }

    public OperationResult CalcularPorcentajeAprobados(string codAsig, string codGrupo, double notaMinima)
    {
        var grupo = GetGrupo(codAsig, codGrupo);
        if (grupo is null) return OperationResult.Fail("Grupo no encontrado.");
        if (grupo.Estudiantes.Count == 0) return OperationResult.Ok(0.0, "No hay estudiantes.");

        var aprobados = grupo.Estudiantes.Count(e => e.CalcularNotaFinal() >= notaMinima);
        double pct = (aprobados * 100.0) / grupo.Estudiantes.Count;
        return OperationResult.Ok(pct, "Porcentaje calculado.");
    }

    private Grupo? GetGrupo(string codAsig, string codGrupo)
    {
        var asig = _docente.BuscarAsignatura(codAsig);
        return asig?.BuscarGrupo(codGrupo);
    }

    private Estudiante? GetEstudiante(string codAsig, string codGrupo, string matricula)
    {
        var grupo = GetGrupo(codAsig, codGrupo);
        return grupo?.Buscar(matricula);
    }
}

public class ListadoCalificacionItem
{
    public string Matricula { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public double Examenes { get; set; }
    public double Practicas { get; set; }
    public double NotaFinal { get; set; }
}
