
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaUniversidad
{
    public abstract class Estudiante
    {
        public string Nombre { get; set; }
        public string Matricula { get; set; }
        public List<double> Calificaciones = new List<double>();

        protected Estudiante(string nombre, string matricula)
        {
            Nombre = nombre;
            Matricula = matricula;
        }

        public OperationResult AgregarCalificacion(double calificacion)
        {
            if(calificacion >= 0 || calificacion <= 100)
            {
                Calificaciones.Add(calificacion);
                return OperationResult.Success("Calificación agregada exitosamente.");
            }
            else
            {
                return OperationResult.Failure("Calificación inválida. Debe estar entre 0 y 100.");
            }
        }

        public double CalcularPromedio()
        {
            if (Calificaciones.Count == 0)
                return 0;
            double suma = Calificaciones.Sum();
            return suma / Calificaciones.Count;
        }

        public abstract string Modalidad();

    }
}
