using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaUniversidad
{
    public class EstudiantePresencial : Estudiante
    { 
        public EstudiantePresencial(string nombre, string matricula) : base(nombre, matricula)
        { 
        }
        public override string Modalidad()
        {
            return "Presencial";
        }
    
    }
}
