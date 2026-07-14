# Gestión de Estudiantes CRUD

Aplicación de escritorio en C# (.NET 8, Windows Forms) para el mantenimiento de estudiantes:
alta, consulta, actualización y eliminación en memoria.

Basado en el ejemplo de clase (Actividad 1), con las siguientes cositas adicionales:

## Novedades respecto a la Actividad 1

- **Navegación entre formularios**: un botón "VER LISTADO" en la pantalla principal
  abre una segunda ventana (`FrmListaEstudiantes`).
- **Listado con DataGridView**: muestra todos los estudiantes registrados en una tabla.
- **Buscador**: filtra el listado por nombre, apellido o cédula.
- **Selección desde el listado**: haciendo doble clic (o con el botón "SELECCIONAR")
  en un estudiante de la tabla, se regresa al formulario principal con sus datos
  ya cargados, listos para consultar, editar o eliminar.
- **Validaciones adicionales**:
  - La cédula debe tener exactamente 10 dígitos numéricos.
  - La pensión debe ser un número válido mayor a cero.
  - Debe seleccionarse el sexo y el semestre antes de grabar.
- **Contador de estudiantes** registrados, visible en el formulario principal.

## Cómo ejecutar

1. Abrir `GestionEstudiantesCRUD.csproj` con Visual Studio (Windows).
2. Compilar y ejecutar (F5).

## Estructura

```
GestionEstudiantesCRUD/
├── Clases/
│   ├── Estudiante.cs      # Entidad estudiante
│   └── Database.cs        # Lista en memoria + búsqueda
├── Form1.cs / .Designer.cs / .resx     # Formulario principal (CRUD)
├── FrmListaEstudiantes.cs / .Designer.cs / .resx  # Formulario de listado
└── Program.cs
```
