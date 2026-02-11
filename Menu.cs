using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaUniversidad
{
    public class Menu
    {  
        private Grupo miGrupo = new Grupo { Id = "INF-101" };

        public void MenuPrincipal()
        {
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE GESTIÓN ACADÉMICA ===");
                Console.WriteLine("1. Agregar Estudiante"); 
                Console.WriteLine("2. Generar Reporte de Aprobados (%)");
                Console.WriteLine("3. Salir");
                Console.Write("\nSeleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        RegistrarEstudiante();
                        break;
                    case "2":
                        MostrarReporteFinal();
                        break;
                    case "3":
                        continuar = false;
                        Console.WriteLine("Saliendo del sistema...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Presione cualquier tecla para reintentar.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void RegistrarEstudiante()
        {
            Console.WriteLine("\n--- Nuevo Registro ---");
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("Matrícula: ");
            string mat = Console.ReadLine();
            Console.Write("Tipo (1: Presencial, 2: Virtual): ");
            string tipo = Console.ReadLine();

            // Aplicando Polimorfismo
            Estudiante est = (tipo == "1")
                ? new EstudiantePresencial(nombre, mat)
                : new EstudianteVirtual(nombre, mat);

            Console.WriteLine("Ingrese notas (escriba -1 para terminar):");
            while (true)
            {
                Console.Write("  Nota: ");
                if (double.TryParse(Console.ReadLine(), out double nota))
                {
                    if (nota == -1) break;
                    var res = est.AgregarCalificacion(nota);
                    Console.WriteLine(res.Message);
                }
            }

            var resInscripcion = miGrupo.AgregarAlumno(est);
            Console.WriteLine($"\n{resInscripcion.Message}. Presione una tecla...");
            Console.ReadKey();
        }

        private void MostrarReporteFinal()
        {
            var resultado = miGrupo.ObtenerPorcentajeAprobados();
            if (resultado.IsSuccess)
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine($"RESULTADO DE GRUPO {miGrupo.Id}");
                Console.WriteLine($"Porcentaje de aprobados: {resultado.Data}%");
                Console.WriteLine("========================================");
            }
            else
            {
                Console.WriteLine($"\nError: {resultado.Message}");
            }
            Console.WriteLine("\nPresione una tecla para volver...");
            Console.ReadKey();
        }
    }
}
