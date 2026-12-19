using System;
using System.Collections.Generic;

namespace ModeloColegio
{
    public class NotaInvalidaException : Exception
    {
        public NotaInvalidaException() : base("La nota debe ser un número entre 0 y 10.") {}
    }

    public class Persona
    {
        public string Nombre { get; private set; }
        public string Apellido { get; private set; }
        public int Dni { get; private set; }

        public Persona(string nombre, string apellido, int dni)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido))
                throw new ArgumentException("Nombre y apellido son obligatorios.");
            if (dni < 10000000 || dni > 99999999)
                throw new ArgumentException("El DNI debe tener 8 dígitos.");
            Nombre = nombre.Trim();
            Apellido = apellido.Trim();
            Dni = dni;
        }

        public virtual void Mostrar()
        {
            Console.WriteLine("Nombre: " + Nombre + " " + Apellido + " | DNI: " + Dni);
        }
    }

    public class Alumno : Persona
    {
        private double nota;
        public int Legajo { get; private set; }
        public double Nota
        {
            get { return nota; }
            set
            {
                if (double.IsNaN(value) || value < 0 || value > 10)
                    throw new NotaInvalidaException();
                nota = value;
            }
        }

        public Alumno(string nombre, string apellido, int dni, int legajo, double nota)
            : base(nombre, apellido, dni)
        {
            if (legajo <= 0) throw new ArgumentException("El legajo debe ser positivo.");
            Legajo = legajo;
            Nota = nota;
        }

        public override void Mostrar()
        {
            base.Mostrar();
            Console.WriteLine("Legajo: " + Legajo + " | Nota: " + Nota);
        }
    }

    public class Docente : Persona
    {
        public string Materia { get; private set; }

        public Docente(string nombre, string apellido, int dni, string materia)
            : base(nombre, apellido, dni)
        {
            if (string.IsNullOrWhiteSpace(materia)) throw new ArgumentException("La materia es obligatoria.");
            Materia = materia.Trim();
        }

        public override void Mostrar()
        {
            base.Mostrar();
            Console.WriteLine("Materia: " + Materia);
        }
    }

    public class Colegio
    {
        private readonly List<Alumno> alumnos = new List<Alumno>();
        private readonly List<Docente> docentes = new List<Docente>();
        public string Nombre { get; private set; }

        public Colegio(string nombre) { Nombre = nombre; }
        public void AgregarAlumno(Alumno a) { alumnos.Add(a); }
        public bool EliminarAlumno(Alumno a) { return alumnos.Remove(a); }
        public int CantAlumnos() { return alumnos.Count; }
        public bool ExisteAlumno(Alumno a) { return alumnos.Contains(a); }
        public Alumno VerAlumno(int pos) { return alumnos[pos]; }

        public void AgregarDocente(Docente d) { docentes.Add(d); }
        public int CantDocentes() { return docentes.Count; }
        public Docente VerDocente(int pos) { return docentes[pos]; }
    }
}
