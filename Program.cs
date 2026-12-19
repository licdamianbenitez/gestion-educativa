using System;
using System.Globalization;
using System.IO;

namespace ModeloColegio
{
    public class Program
    {
        public static int Main(string[] args)
        {
            if (args.Length == 1 && args[0] == "--self-test")
                return Pruebas();
            if (args.Length > 1 || (args.Length == 1 && args[0] != "--demo"))
            {
                Console.Error.WriteLine("Uso: Colegio [--demo | --self-test]");
                return 2;
            }
            Colegio colegio = new Colegio("Colegio");
            if (args.Length == 1)
            {
                Inscribir(colegio, new Alumno("Alumna", "Ejemplo", 10000001, 1, 8));
                Inscribir(colegio, new Alumno("Alumno", "Ejemplo", 10000002, 2, 5));
                Inscribir(colegio, new Alumno("Alumna", "Prueba", 10000003, 3, 9));
                IncorporarDocente(colegio, new Docente("Docente", "Ejemplo", 10000004, "Matemática"));
            }
            while (true)
            {
                Console.WriteLine("\n----- " + colegio.Nombre + " -----\n1. Inscribir alumno\n2. Mostrar alumnos\n3. Buscar alumno por legajo\n4. Mostrar aprobados recursivamente\n5. Cambiar nota\n6. Eliminar alumno\n7. Incorporar docente\n8. Mostrar docentes\n0. Salir");
                string opcion = Console.ReadLine();
                if (opcion == null || opcion.Trim() == "0") return 0;
                try
                {
                    switch (opcion.Trim())
                    {
                        case "1":
                            Inscribir(colegio, new Alumno(Pedir("Nombre"), Pedir("Apellido"),
                                Entero("DNI"), Entero("Legajo"), PedirNota()));
                            Console.WriteLine("Alumno inscripto.");
                            break;
                        case "2":
                            if (colegio.CantAlumnos() == 0) Console.WriteLine("No hay alumnos.");
                            for (int i = 0; i < colegio.CantAlumnos(); i++) colegio.VerAlumno(i).Mostrar();
                            break;
                        case "3":
                            ObtenerAlumno(colegio).Mostrar();
                            break;
                        case "4":
                            if (MostrarAprobados(colegio, 0, true) == 0)
                                Console.WriteLine("No hay aprobados.");
                            break;
                        case "5":
                            ObtenerAlumno(colegio).Nota = PedirNota();
                            Console.WriteLine("Nota actualizada.");
                            break;
                        case "6":
                            colegio.EliminarAlumno(ObtenerAlumno(colegio));
                            Console.WriteLine("Alumno eliminado.");
                            break;
                        case "7":
                            IncorporarDocente(colegio, new Docente(Pedir("Nombre"), Pedir("Apellido"),
                                Entero("DNI"), Pedir("Materia")));
                            Console.WriteLine("Docente incorporado.");
                            break;
                        case "8":
                            if (colegio.CantDocentes() == 0) Console.WriteLine("No hay docentes.");
                            for (int i = 0; i < colegio.CantDocentes(); i++) colegio.VerDocente(i).Mostrar();
                            break;
                        default: Console.WriteLine("Opción incorrecta."); break;
                    }
                }
                catch (EndOfStreamException) { return 0; }
                catch (ArgumentException e) { Console.WriteLine("Error: " + e.Message); }
                catch (NotaInvalidaException e) { Console.WriteLine("Error: " + e.Message); }
            }
        }

        static string Pedir(string campo)
        {
            Console.Write(campo + ": ");
            string valor = Console.ReadLine();
            if (valor == null) throw new EndOfStreamException();
            return valor.Trim();
        }

        static int Entero(string campo)
        {
            int valor;
            if (!int.TryParse(Pedir(campo), out valor))
                throw new ArgumentException(campo + ": se esperaba un entero.");
            return valor;
        }

        static double PedirNota()
        {
            double nota;
            if (!double.TryParse(Pedir("Nota").Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out nota))
                throw new NotaInvalidaException();
            return nota;
        }

        static Alumno Buscar(Colegio c, int legajo)
        {
            for (int i = 0; i < c.CantAlumnos(); i++)
                if (c.VerAlumno(i).Legajo == legajo) return c.VerAlumno(i);
            return null;
        }

        static Alumno ObtenerAlumno(Colegio c)
        {
            Alumno a = Buscar(c, Entero("Legajo"));
            if (a == null) throw new ArgumentException("No existe alumno con ese legajo.");
            return a;
        }

        static bool DniExiste(Colegio c, int dni)
        {
            for (int i = 0; i < c.CantAlumnos(); i++)
                if (c.VerAlumno(i).Dni == dni) return true;
            for (int i = 0; i < c.CantDocentes(); i++)
                if (c.VerDocente(i).Dni == dni) return true;
            return false;
        }

        static void Inscribir(Colegio c, Alumno a)
        {
            if (Buscar(c, a.Legajo) != null) throw new ArgumentException("El legajo ya existe.");
            if (DniExiste(c, a.Dni)) throw new ArgumentException("El DNI ya está registrado.");
            c.AgregarAlumno(a);
        }

        static void IncorporarDocente(Colegio c, Docente d)
        {
            if (DniExiste(c, d.Dni)) throw new ArgumentException("El DNI ya está registrado.");
            c.AgregarDocente(d);
        }

        static int MostrarAprobados(Colegio c, int pos, bool imprimir)
        {
            if (pos == c.CantAlumnos()) return 0;
            Alumno a = c.VerAlumno(pos);
            bool aprobado = a.Nota >= 7;
            if (aprobado && imprimir) a.Mostrar();
            return (aprobado ? 1 : 0) + MostrarAprobados(c, pos + 1, imprimir);
        }

        static void Verificar(bool ok, string caso)
        {
            if (!ok) throw new InvalidOperationException("Falló: " + caso);
            Console.WriteLine("OK: " + caso);
        }

        static bool Rechaza<T>(Action accion) where T : Exception
        {
            try { accion(); return false; }
            catch (T) { return true; }
        }

        static int Pruebas()
        {
            Colegio c = new Colegio("Test");
            Verificar(MostrarAprobados(c, 0, false) == 0, "recursión en lista vacía");
            Alumno a = new Alumno("Alumno", "Prueba", 10000005, 1, 7);
            Inscribir(c, a);
            Inscribir(c, new Alumno("Alumno", "Prueba", 10000006, 2, 6.99));
            Verificar(Buscar(c, 1) == a && Buscar(c, 99) == null, "búsqueda por legajo");
            Verificar(MostrarAprobados(c, 0, false) == 1, "aprobación desde 7");
            Verificar(Rechaza<ArgumentException>(() => Inscribir(c,
                new Alumno("Alumno", "Prueba", 10000007, 1, 8))), "legajo duplicado");
            Verificar(Rechaza<NotaInvalidaException>(() => a.Nota = 11) &&
                Rechaza<NotaInvalidaException>(() => a.Nota = double.NaN) && a.Nota == 7,
                "rango y conservación de la nota válida");
            Docente d = new Docente("Docente", "Prueba", 10000007, "Física");
            IncorporarDocente(c, d);
            Verificar(c.VerDocente(0) == d && Rechaza<ArgumentException>(() =>
                Inscribir(c, new Alumno("Alumno", "Prueba", d.Dni, 7, 8))), "docente y DNI duplicado");
            Verificar(c.EliminarAlumno(a) && Buscar(c, 1) == null, "baja de alumno");
            return 0;
        }
    }
}
