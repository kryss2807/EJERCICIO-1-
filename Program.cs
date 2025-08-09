using System;

// Clase que representa un libro
public class Libro
{
    // Atributos
    public string Nombre { get; set; }
    public string Autor { get; set; }
    public int AnioEdicion { get; set; }

    // Constructor
    public Libro(string nombre, string autor, int anioEdicion)
    {
        this.Nombre = nombre;
        this.Autor = autor;
        this.AnioEdicion = anioEdicion;
    }

    // Métodos para acceder a los atributos
    public string nombre
    {
        get => Nombre;
        set => Nombre = value;
    }

    public string autor
    {
        get => Autor;
        set => Autor = value;
    }

    public int anioEdicion
    {
        get => AnioEdicion;
        set
        {
            if (value > 0)
            {
                AnioEdicion = value;
            }
            else
            {
                throw new ArgumentException("El año de edición debe ser mayor a 0");
            }
        }
    }

    // Método para mostrar la información
    public void MostrarInformacion()
    {
        Console.WriteLine($"📖 Título: {Nombre}, Autor: {Autor}, Año de edición: {AnioEdicion}");
    }

    // Método para evaluar si el libro tiene menos de un año
    public void EvaluarAntiguedad()
    {
        int anioActual = DateTime.Now.Year;
        if ((anioActual - AnioEdicion) < 1)
        {
            Console.WriteLine("✅ El libro tiene menos de 1 año de antigüedad.");
        }
        else
        {
            Console.WriteLine("⚠️ El libro tiene más de 1 año de antigüedad.");
        }
    }
}

// Clase principal
class Program
{
    static void Main(string[] args)
    {
        // Crear objeto libro
        var miLibro = new Libro("C# Avanzado", "Juan Pérez", 2025);
        
        // Mostrar info y evaluar antigüedad
        miLibro.MostrarInformacion();
        miLibro.EvaluarAntiguedad();

        // Cambiar año para probar
        miLibro.anioEdicion = 2023;
        miLibro.MostrarInformacion();
        miLibro.EvaluarAntiguedad();
    }
}