using SQLite;

namespace FifaApp.Models;

// Une un torneo con un participante (un alumno puede estar en varios torneos)
[Table("inscripciones")]
public class Inscripcion
{
    #region COLUMNAS

    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int CodTorneo { get; set; }

    [MaxLength(15)]
    public string Usuario { get; set; } = "";

    // Texto único "codTorneo:usuario". Evita que un alumno se inscriba dos veces en el mismo torneo.
    [MaxLength(30), Unique]
    public string Clave { get; set; } = "";

    #endregion
}
