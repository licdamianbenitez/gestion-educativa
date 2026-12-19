# Colegio | School Student Registry

Proyecto de consola en C# que amplía el ModeloColegio del ejercicio de POO. Permite inscribir y eliminar alumnos, consultar por legajo, editar notas, listar aprobados mediante recursión y registrar docentes y sus materias.

**Origen:** se usó el código de ModeloColegio pegado en la conversación de POO como base. Se conservaron `Persona`, `Alumno`, `Docente`, `Colegio`, `NotaInvalidaException` y las operaciones principales. Esta ampliación asistida por IA agrega validación de rango y duplicados, altas de docentes, bajas, edición y pruebas. No es una copia íntegra del parcial original.

## Ejecución

Requiere el SDK de .NET 8. No tiene dependencias externas. Abrí `Colegio.sln` en Visual Studio con soporte para .NET 8, o en la terminal ejecutá:

```sh
dotnet build Colegio.sln
dotnet run --project Colegio.csproj
dotnet run --project Colegio.csproj -- --demo
dotnet run --project Colegio.csproj -- --self-test
```

`--demo` carga tres alumnos y un docente ficticios. Sin ese argumento el registro empieza vacío. Los datos se mantienen en memoria y se pierden al salir. Usá solo datos ficticios al compartir capturas. Nota decimal de 0 a 10 (acepta coma o punto), aprobación desde 7 y DNI de 8 dígitos según el ejercicio.

## Diseño

Las clases no muestran ni exponen colecciones completas. `Program` realiza el recorrido para buscar, validar duplicados y listar. `Persona.Mostrar()` se especializa en las dos clases hijas. La función recursiva avanza por posición y termina cuando alcanza la cantidad de alumnos.

```mermaid
classDiagram
    Persona <|-- Alumno
    Persona <|-- Docente
    Colegio "1" o-- "*" Alumno
    Colegio "1" o-- "*" Docente
    Alumno ..> NotaInvalidaException
    Program ..> Colegio
```

## English summary

An academic C# console application with student enrollment, grades, teacher records, and a recursive pass list. Run with the commands above; demo records are fictitious and the data is in memory.
