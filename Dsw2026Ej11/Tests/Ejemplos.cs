using Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Tests;


internal class Ejemplos
{
    //Agregar 3 alumnos a la lista
    //Listar por consola los alumnos
    //Buscar por nombre un alumno que exista y mostrar por consola
    //Buscar por nombre un alumno que no exista y mostrar por consola el texto "No existe"
    //Eliminar un alumno y listar por consola los alumnos
    //Eliminar el primer elemento de la lista y listar por consola los alumnos
    public static void EjemploList()
    {
        Console.WriteLine("\n *** EJEMPLO CON LIST ***");
        var casoList = new CasoList();

        var a1 = new Alumno(1, "Facundo", 7.0);
        var a2 = new Alumno(2, "Maria", 8.5);
        var a3 = new Alumno(3, "Martin", 9.0);

        casoList.AgregarAlumno(a1);
        casoList.AgregarAlumno(a2);
        casoList.AgregarAlumno(a3);

        Console.WriteLine("--- Alumnos en la lista ---");
        foreach(var a in casoList.ObtenerAlumnos()) Console.WriteLine(a);

        Console.WriteLine("\n---Buscando 'Facundo' ---");
        var encontrado = casoList.BuscarPorNombre("Facundo");
        Console.WriteLine(encontrado != null ? encontrado.ToString(): "No existe");

        Console.WriteLine("\n--- Buscando 'Pedro' ---");
        var noEncontrado = casoList.BuscarPorNombre("Pedro");
        Console.WriteLine(noEncontrado != null ? noEncontrado.ToString() : "No existe");

        Console.WriteLine("\n--- Eliminando a Maria ---");
        casoList.EliminarAlumno(a2);
        foreach (var a in casoList.ObtenerAlumnos()) Console.WriteLine(a);

        Console.WriteLine("\n--- Eliminando el primer elemento (Pos 0) ---");
        casoList.EliminarEnPosicion(0);
        foreach (var a in casoList.ObtenerAlumnos()) Console.WriteLine(a);
    }

    //Agregar 3 alumnos al diccionario
    //Listar por consola los alumnos
    //Buscar un alumno por clave y mostrar por consola
    //Buscar un alumno por clave, pero que no exista, y mostrar por consola el texto "No existe"
    //Eliminar un alumno por clave y listar por consola los alumnos
    public static void EjemploDictionary()
    {
        Console.WriteLine("\n *** EJEMPLO CON DICTIONARY ***");
        var casoDictionary = new CasoDictionary();

        var a1 = new Alumno(101, "Carlos", 6.5);
        var a2 = new Alumno(102, "Ana", 8.0);
        var a3 = new Alumno(103, "Lisa", 9.5);

        casoDictionary.AgregarAlumno(a1.Id, a1);
        casoDictionary.AgregarAlumno(a2.Id, a2);
        casoDictionary.AgregarAlumno(a3.Id, a3);

        Console.WriteLine("--- Alumnos en diccionario ---");
        foreach (var kvp in casoDictionary.ObtenerDiccionario())
            Console.WriteLine($"Clave {kvp.Key} : {kvp.Value}");

        Console.WriteLine("\n--- Buscando clave 102 ---");
        var enc = casoDictionary.BuscarAlumno(102);
        Console.WriteLine(enc != null ? enc.ToString() : "No existe");

        Console.WriteLine("\n--- Buscando clave 999 ---");
        var noEnc = casoDictionary.BuscarAlumno(999);
        Console.WriteLine(noEnc != null ? noEnc.ToString() : "No existe");

        Console.WriteLine("\n--- Eliminando clave 101 ---");
        casoDictionary.EliminarAlumno(101);
        foreach (var kvp in casoDictionary.ObtenerDiccionario())
            Console.WriteLine($"Clave: {kvp.Key} - {kvp.Value}");

    }

    //Realizar una llamada a cada método definido en CasoLinq y mostar por consola según corresponda
    public static void EjemploLinq()
    {
        Console.WriteLine("\n *** EJEMPLO CON LINQ ***");

        var libros = Libro.CrearLista();
        var casoLinq = new CasoLinq(libros);

        Console.WriteLine($"1. Primero: {casoLinq.GetPrimero()?.Titulo}");
        Console.WriteLine($"2. Ultimo: {casoLinq.GetUltimo()?.Titulo}");
        Console.WriteLine($"3. Suma de precios: {casoLinq.GetTotalPrecios():C2}");
        Console.WriteLine($"4. Promeio de precios: {casoLinq.GetPromedioPrecios():C2}");

        Console.WriteLine("\n5. Libros con Id > 15:");
        foreach (var l in casoLinq.GetListById())
        {
            Console.WriteLine($"- {l.Titulo}(Id: {l.Id})");
        }

        Console.WriteLine("\n6. Libros formato moneda:");
        foreach (var s in casoLinq.GetLibros())
            Console.WriteLine($" - {s}");

        Console.WriteLine($"\n7. Mayor precio: {casoLinq.GetMayorPrecio()?.Titulo} ({casoLinq.GetMayorPrecio()?.Precio:C2})");
        Console.WriteLine($"8. Menor precio: {casoLinq.GetMenorPrecio()?.Titulo} ({casoLinq.GetMenorPrecio()?.Precio:C2})");

        Console.WriteLine("\n9. Libros con precio mayor al promedio:");
        foreach (var l in casoLinq.GetMayorPromedio())
            Console.WriteLine($" - {l.Titulo} (${l.Precio})");

        Console.WriteLine("\n10. Libros ordenados descendente:");
        foreach (var l in casoLinq.getLibrosOrdenados())
            Console.WriteLine($" - {l.Titulo}");
    }
}
