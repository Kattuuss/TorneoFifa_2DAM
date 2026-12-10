using SQLite;

namespace FifaApp.Models;

// Un torneo: tipo (Navidad, Semana Santa o Fin de Curso), año y número de plazas.
// Cada propiedad con get/set es una COLUMNA de la tabla "torneos".
[Table("torneos")]
public class Torneo
{
    #region COLUMNAS

    // Clave primaria: la base de datos le pone el número sola (1, 2, 3...)
    [PrimaryKey, AutoIncrement]
    public int CodTorneo { get; set; }

    [MaxLength(20)]
    public string Nombre { get; set; } = "";

    [MaxLength(4)]
    public string Anio { get; set; } = "";

    // Plazas del torneo: siempre 2, 4, 8, 16, 32 o 64
    public int NumParticipantes { get; set; }

    // Pasa a false cuando se juega la final
    public bool Activo { get; set; } = true;

    // Texto único "Nombre Año" (por ejemplo "Navidad 2026"). Sirve para que la base de datos
    // no deje registrar dos veces el mismo torneo.
    [MaxLength(30), Unique]
    public string Clave { get; set; } = "";

    #endregion

    #region PROPIEDADES

    [Ignore]
    public string Titulo
    {
        get { return Nombre + " " + Anio; }
    }

    // TODO: Añadir propiedad para la captación del número de rondas

    #endregion
}
