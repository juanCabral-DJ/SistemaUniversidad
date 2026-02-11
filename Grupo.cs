using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaUniversidad
{
    public class Grupo
    {
        public string Id { get; set; }
        private List<Estudiante> estudiantes = new List<Estudiante>();

        public OperationResult AgregarAlumno(Estudiante estudiante)
        {
            if (estudiantes.Count >= 30)
            {
                return OperationResult.Failure("No se pueden agregar más estudiantes. El grupo ya tiene 30 estudiantes.");
            }
            else if (estudiantes.Any(e => e.Matricula == estudiante.Matricula))
            {
                return OperationResult.Failure("No se pueden agregar estudiantes con la misma matrícula.");
            }
            else
            {
                estudiantes.Add(estudiante);
                return OperationResult.Success("Estudiante agregado exitosamente.");
            }
        }

        public OperationResult ObtenerPorcentajeAprobados()
        {
            if (estudiantes.Count == 0)
            {
                return OperationResult.Failure("No hay estudiantes en el grupo para calcular el porcentaje de aprobados.");
            }
            int aprobados = estudiantes.Count(e => e.CalcularPromedio() >= 70);
            double porcentaje = (double)aprobados / estudiantes.Count * 100;
            return OperationResult.Success("Porcentaje de aprobados calculado exitosamente.", porcentaje);
        }
    }
}
