
using System;
using System.Globalization;
using UniversityApp.Domain;
using UniversityApp.Services;

namespace UniversityApp;


/* 
 * enlace de github: https://github.com/palc0/Gestion-de-estudiantes
*/

internal class Program
{
    private static UniversidadService _svc = new UniversidadService();

    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        SeedDemo(); // Carga mínima para pruebas rápidas (puedes comentarlo)

        while (true)
        {
            Console.WriteLine("\nControl Académico - Menú Principal");
            Console.WriteLine("1) Crear asignatura");
            Console.WriteLine("2) Crear grupo en una asignatura");
            Console.WriteLine("3) Agregar estudiante a un grupo");
            Console.WriteLine("4) Registrar calificación (Examen/Práctica)");
            Console.WriteLine("5) Mostrar listado de calificaciones por grupo");
            Console.WriteLine("6) Calcular % de aprobados por grupo (nota final ≥ 70)");
            Console.WriteLine("0) Salir");
            Console.Write("Seleccione una opción: ");
            var op = Console.ReadLine()?.Trim();

            try
            {
                switch (op)
                {
                    case "1":
                        CrearAsignatura();
                        break;
                    case "2":
                        CrearGrupo();
                        break;
                    case "3":
                        AgregarEstudiante();
                        break;
                    case "4":
                        RegistrarCalificacion();
                        break;
                    case "5":
                        ListadoCalificaciones();
                        break;
                    case "6":
                        PorcentajeAprobados();
                        break;
                    case "0":
                        Console.WriteLine("Saliendo...");
                        return;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
            }
        }
    }

    private static void CrearAsignatura()
    {
        Console.Write("Código de asignatura: ");
        var codigo = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.Write("Nombre de asignatura: ");
        var nombre = Console.ReadLine()?.Trim() ?? string.Empty;

        var res = _svc.CrearAsignatura(codigo, nombre);
        PrintResult(res);
    }

    private static void CrearGrupo()
    {
        Console.Write("Código de asignatura: ");
        var codigo = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.Write("Código del grupo (ej: G1, N2, 01): ");
        var codGrupo = Console.ReadLine()?.Trim() ?? string.Empty;

        var res = _svc.CrearGrupo(codigo, codGrupo);
        PrintResult(res);
    }

    private static void AgregarEstudiante()
    {
        Console.Write("Código de asignatura: ");
        var codAsig = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.Write("Código de grupo: ");
        var codGrupo = Console.ReadLine()?.Trim() ?? string.Empty;

        Console.Write("Matrícula: ");
        var matricula = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.Write("Nombre: ");
        var nombre = Console.ReadLine()?.Trim() ?? string.Empty;

        Console.Write("Tipo (P=Presencial / D=Distancia): ");
        var tipoStr = Console.ReadLine()?.Trim().ToUpperInvariant() ?? "P";
        TipoEstudiante tipo = (tipoStr == "D") ? TipoEstudiante.Distancia : TipoEstudiante.Presencial;

        var res = _svc.AgregarEstudiante(codAsig, codGrupo, matricula, nombre, tipo);
        PrintResult(res);
    }

    private static void RegistrarCalificacion()
    {
        Console.Write("Código de asignatura: ");
        var codAsig = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.Write("Código de grupo: ");
        var codGrupo = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.Write("Matrícula del estudiante: ");
        var matricula = Console.ReadLine()?.Trim() ?? string.Empty;

        Console.Write("Tipo de nota (E=Examen / P=Práctica): ");
        var t = Console.ReadLine()?.Trim().ToUpperInvariant() ?? "E";
        TipoNota tipo = (t == "P") ? TipoNota.Practica : TipoNota.Examen;

        Console.Write("Valor de la calificación (0-100): ");
        var valStr = Console.ReadLine()?.Trim()?.Replace(',', '.') ?? "0";
        if (!double.TryParse(valStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var valor))
        {
            Console.WriteLine("Valor inválido.");
            return;
        }

        var res = _svc.RegistrarCalificacion(codAsig, codGrupo, matricula, tipo, valor);
        PrintResult(res);
    }

    private static void ListadoCalificaciones()
    {
        Console.Write("Código de asignatura: ");
        var codAsig = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.Write("Código de grupo: ");
        var codGrupo = Console.ReadLine()?.Trim() ?? string.Empty;

        var res = _svc.ObtenerListadoCalificaciones(codAsig, codGrupo);
        if (!res.Success)
        {
            PrintResult(res);
            return;
        }

        var listado = res.Data as System.Collections.Generic.List<ListadoCalificacionItem>;
        Console.WriteLine($"\nListado de calificaciones - {codAsig}/{codGrupo}");
        Console.WriteLine("Matricula | Nombre                 | Tipo        | Exámenes | Prácticas | Nota Final");
        Console.WriteLine("----------+------------------------+-------------+----------+-----------+-----------");
        foreach (var item in listado!)
        {
            Console.WriteLine($"{item.Matricula,-9} | {item.Nombre,-22} | {item.Tipo,-11} | {item.Examenes,8:F2} | {item.Practicas,9:F2} | {item.NotaFinal,9:F2}");
        }
        Console.WriteLine();
    }

    private static void PorcentajeAprobados()
    {
        Console.Write("Código de asignatura: ");
        var codAsig = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.Write("Código de grupo: ");
        var codGrupo = Console.ReadLine()?.Trim() ?? string.Empty;

        var res = _svc.CalcularPorcentajeAprobados(codAsig, codGrupo, 70.0);
        if (!res.Success)
        {
            PrintResult(res);
            return;
        }

        double pct = res.Data;
        Console.WriteLine($"\n% de aprobados en {codAsig}/{codGrupo} (nota final ≥ 70): {pct:F2}%\n");
    }

    private static void PrintResult(OperationResult result)
    {
        Console.WriteLine(result.Success ? $"[OK] {result.Message}" : $"[FAIL] {result.Message}");
    }

    private static void SeedDemo()
    {
        _svc.CrearAsignatura("P1", "Programación I");
        _svc.CrearGrupo("P1", "G1");
        _svc.AgregarEstudiante("P1", "G1", "EST001", "Ana Pérez", TipoEstudiante.Presencial);
        _svc.AgregarEstudiante("P1", "G1", "EST002", "Luis Gómez", TipoEstudiante.Distancia);

        _svc.RegistrarCalificacion("P1", "G1", "EST001", TipoNota.Examen, 80);
        _svc.RegistrarCalificacion("P1", "G1", "EST001", TipoNota.Practica, 90);
        _svc.RegistrarCalificacion("P1", "G1", "EST002", TipoNota.Examen, 60);
        _svc.RegistrarCalificacion("P1", "G1", "EST002", TipoNota.Practica, 75);
    }
}
