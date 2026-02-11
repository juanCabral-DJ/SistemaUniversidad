using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaUniversidad
{
    public class EstudianteVirtual : Estudiante
    {
        public EstudianteVirtual(string nombre, string matricula) : base(nombre, matricula)
        {
        }
        public override string Modalidad()
        {
            return "virtual";
        }
    }
}
