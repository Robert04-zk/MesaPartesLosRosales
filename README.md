# Mesa de partes digital – Consultorio LOS ROSALES (Cajamarca)

Prototipo en C# (.NET 8, consola) para el desafío "Del archivador al algoritmo" – Fundamentos de Programación (CIIN1205P).

## Qué hace
Permite registrar, validar, buscar, ordenar y guardar en archivo los expedientes de un consultorio.

## Módulos
| Archivo | Responsabilidad |
|---|---|
| Program.cs | Menú de consola y control del flujo |
| Validaciones.cs | Validar DNI, nombre, celular, tipo y fecha |
| Expedientes.cs | Arreglos paralelos (Almacen), registro, consulta y listado |
| BusquedaOrden.cs | Búsqueda lineal/binaria y ordenamiento por selección |
| Archivos.cs | Persistencia en expedientes.txt (campos separados por barra vertical) |
| Pruebas.cs | 31 casos de prueba automatizados |

## Reglas de validación
- DNI: 8 dígitos.
- Nombre: al menos 2 palabras, solo letras.
- Celular: 9 dígitos y empieza en 9.
- Trámite: opción del 1 al 4.
- Duplicado: mismo DNI, trámite y fecha.

## Cómo ejecutar
    dotnet run                 # abre el menú
    dotnet run -- pruebas      # ejecuta los casos de prueba