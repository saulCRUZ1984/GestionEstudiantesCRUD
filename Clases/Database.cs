using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEstudiantesCRUD.Clases
{
    public static class Database
    {
        public static List<Estudiante> estudiantes = new List<Estudiante>();

        // Busca estudiantes cuyo nombre, apellido o cédula contengan el texto indicado.
        // Si el filtro viene vacío, devuelve la lista completa.
        public static List<Estudiante> Buscar(string filtro)
        {
            if (string.IsNullOrWhiteSpace(filtro))
            {
                return estudiantes;
            }

            string filtroMin = filtro.Trim().ToLower();

            return estudiantes.Where(x =>
                x.Nombres.ToLower().Contains(filtroMin) ||
                x.Apellidos.ToLower().Contains(filtroMin) ||
                x.Cedula.ToLower().Contains(filtroMin)
            ).ToList();
        }
    }
}
