using SQLite;

namespace FifaApp.Models;

// Un partido del cuadro. Se identifica por torneo + ronda + posición dentro de la ronda.
// El ganador del partido (ronda r, posición p) pasa al partido (ronda r+1, posición p/2).
[Table("partidos")]
public class Partido
{
    #region COLUMNAS

    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // Texto único "torneo-ronda-posición" (por ejemplo "3-1-0")
    [MaxLength(30), Unique]
    public string Clave { get; set; } = "";

    public int CodTorneo { get; set; }
    public int Ronda { get; set; }
    public int Posicion { get; set; }

    // Usuarios de los dos jugadores (vale null mientras no se sepan)
    [MaxLength(15)]
    public string Local { get; set; }

    [MaxLength(15)]
    public string Visitante { get; set; }

    // true si el jugador no tiene rival en la primera ronda y pasa directo a la siguiente
    public bool PasaDirecto { get; set; }

    // Goles: null mientras el partido no se ha jugado
    public int? GolesLocal { get; set; }
    public int? GolesVisitante { get; set; }

    #endregion

    #region PROPIEDADES
    
    // Estado del partido. Si ha finalizado
    [Ignore]
    public bool Jugado
    {
        get { return GolesLocal.HasValue && GolesVisitante.HasValue; }
    }

    // Estado del partido. Si está listo o no (tiene los dos jugadores y no es un "pasa directo")
    [Ignore]
    public bool Listo
    {
        get { return !PasaDirecto && Local != null && Visitante != null; }
    }

    // Usuario del ganador (null si todavía no se sabe)
    [Ignore]
    public string Ganador
    {
        get
        {
            if (PasaDirecto)
            {
                if (Local != null) return Local;
                return Visitante;
            }
            if (!Jugado) return null;
            if (GolesLocal > GolesVisitante) return Local;
            return Visitante;
        }
    }

    // Usuario del perdedor (null si todavía no se sabe)
    [Ignore]
    public string Perdedor
    {
        get
        {
            if (PasaDirecto || !Jugado) return null;
            if (GolesLocal > GolesVisitante) return Visitante;
            return Local;
        }
    }

    #endregion
}
