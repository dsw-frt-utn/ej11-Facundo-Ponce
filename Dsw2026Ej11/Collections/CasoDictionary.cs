using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Collections;

//Crear un diccionario donde la clave sea el legajo y el valor el alumno
//Incluir un método para agregar un alumno al diccionario
//Incluir un método para buscar un alumno utilizando la clave
//Incluir un método para retornar el diccionario
//Incluir un método para eliminar un alumno utilizando la clave
public class CasoDictionary
{
    private readonly Dictionary<int, Alumno> _diccionarioAlumnos = new Dictionary<int, Alumno>();
    public void AgregarAlumno (int legajo, Alumno alumno)
    {
        _diccionarioAlumnos.TryAdd(legajo, alumno);
    }

    public Alumno BuscarAlumno (int legajo)
    {
        _diccionarioAlumnos.TryGetValue(legajo, out Alumno alumnoEncontrado);
        return alumnoEncontrado;
    }

    public IEnumerable<KeyValuePair<int, Alumno>> ObtenerDiccionario()
    {
        return _diccionarioAlumnos;
    }

    public void EliminarAlumno (int legajo)
    {
        _diccionarioAlumnos.Remove(legajo);
    }
}
