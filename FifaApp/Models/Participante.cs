using SQLite;

namespace FifaApp.Models;

// Un alumno. Su clave primaria es la parte del correo que va antes de la @
// (por ejemplo "alopezr001"), porque es única y no cambia.
[Table("participantes")]
public class Participante
{
    #region COLUMNAS

    [PrimaryKey, MaxLength(15)]
    public string Usuario { get; set; } = "";

    [MaxLength(50)]
    public string Nombre { get; set; } = "";

    [MaxLength(100)]
    public string Apellidos { get; set; } = "";

    [MaxLength(50)]
    public string Curso { get; set; } = "";

    #endregion

    #region PROPIEDADES

    [Ignore]
    public string NombreCompleto
    {
        get { return Nombre + " " + Apellidos; }
    }

    [Ignore]
    public string Detalle
    {
        get { return Usuario + " · " + Curso; }
    }

    #endregion
}
