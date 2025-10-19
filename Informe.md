
# Informe Técnico — Control Académico con POO (.NET 8 Console)

## 1. Objetivo
- Aplicar herencia, clases derivadas y polimorfismo para modelar estudiantes.
- Implementar entrada de datos desde teclado.
- Manejar almacenamiento **en memoria** con listas (arrays dinámicos).
- Generar listados de calificaciones y % de aprobados por grupo.
- Implementar manejo de errores mediante `OperationResult`.

## 2. Diseño de Clases (POO)
- `Estudiante` (abstracta): propiedades `Matricula`, `Nombre`, `Tipo`, colección `Notas`; métodos `CalcularNotaFinal()` (abstracto), `PromedioExamenes()`, `PromedioPracticas()`.
- `EstudiantePresencial` y `EstudianteDistancia` (derivadas): **sobrescriben** `CalcularNotaFinal()` con distintos pesos (70/30 vs 60/40).
- `RegistroNota`: `Tipo` (Examen/Practica), `Valor`, `Fecha`.
- `Grupo`: `Codigo`, `Estudiantes`.
- `Asignatura`: `Codigo`, `Nombre`, `Grupos`.
- `Docente`: `Nombre`, `Asignaturas`.
- `OperationResult`: `message`, `success`, `data` (**dynamic**). Métodos de fábrica `Ok`/`Fail`.

## 3. Funcionalidades
- Crear asignaturas y grupos.
- Agregar estudiantes a un grupo por matrícula y tipo (presencial/distancia).
- Registrar calificaciones (examen/práctica).
- Listar calificaciones con promedios y nota final por estudiante.
- Calcular porcentaje de aprobados (umbral configurable, por defecto 70).

## 4. Entrada/Salida
- Interfaz de consola con menú principal.
- Validaciones básicas (rango de 0–100 en calificaciones, existencia de entidades, duplicados).

## 5. Estructuras de Datos
- `List<T>` como arreglo dinámico: `List<Asignatura>`, `List<Grupo>`, `List<Estudiante>`, `List<RegistroNota>`.

## 6. Manejo de Errores
- Todas las operaciones de dominio retornan `OperationResult`:
  - `Success=true/false`
  - `Message=texto amigable`
  - `Data=resultado o null`

## 7. Escalabilidad y Reutilización
- Separación de **Dominio** y **Servicios**.
- Polimorfismo facilita incorporar nuevos tipos de estudiantes o reglas de evaluación (basta con nuevas clases derivadas que sobreescriban `CalcularNotaFinal()`).
- `UniversidadService` centraliza reglas de negocio y orquestación.

## 8. Ejemplo de Uso
```
1) Crear asignatura: INF-101
2) Crear grupo: G1
3) Agregar estudiante: 2025001, Ana Pérez, Presencial
4) Registrar examen: 80
4) Registrar prácticas: 90
5) Listado -> Nota final ≈ 83.00
6) % Aprobados (≥70) -> 100.00%
```

## 9. Trabajo Futuro
- Persistencia (archivos/JSON) si fuese requerido (no solicitado).
- Reportes a PDF/CSV.
- Reglas de evaluación parametrizables por asignatura/grupo.
- Tests unitarios.

---

**Autor:** (Tu Nombre)  
**Repositorio:** (Añade el enlace a tu GitHub)
