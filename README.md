
# UniversityApp (Console, .NET 8)

Sistema de control académico **en memoria** usando POO (herencia, clases derivadas, polimorfismo) y entrada por teclado.

## Características clave
- Estudiantes **Presenciales** y **a Distancia** (polimorfismo en `CalcularNotaFinal()`).
- Agregar estudiantes por **asignatura/grupo**.
- Registrar **calificaciones** (Examen/Práctica).
- Listar calificaciones por grupo.
- Calcular **% de aprobados** (nota final ≥ 70).
- Manejo de errores con `OperationResult { message, success, data }`.

## Estructura
```
src/
  Domain/
    OperationResult.cs
    Enums.cs
    RegistroNota.cs
    Estudiante.cs
    EstudiantePresencial.cs
    EstudianteDistancia.cs
    Grupo.cs
    Asignatura.cs
    Docente.cs
  Services/
    UniversidadService.cs
  Program.cs
UniversityApp.csproj
```

## Cálculo de nota final
- **Presencial:** Exámenes 70% + Prácticas 30%
- **Distancia:** Exámenes 60% + Prácticas 40%

> Los pesos existen para **evidenciar polimorfismo**. Si tu caso requiere otros pesos, ajusta los `override`.

## Requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/)

## Cómo ejecutar
```bash
cd src
dotnet run
```
> El programa trae un `SeedDemo()` con una asignatura/grupo y dos estudiantes para probar.

## GitHub (sugerido)
```bash
git init
git add .
git commit -m "POO: alumnos, grupos, notas; polimorfismo y OperationResult"
git branch -M main
git remote add origin https://github.com/<tu-usuario>/university-app.git
git push -u origin main
```

## Licencia
MIT
