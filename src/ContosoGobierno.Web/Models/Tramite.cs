namespace ContosoGobierno.Web.Models;

/// <summary>
/// Modelo que representa un trámite ciudadano de Contoso Gobierno.
/// </summary>
public class Tramite
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public List<string> Requisitos { get; set; } = new();
    public decimal Costo { get; set; }
    public string TiempoEstimado { get; set; } = string.Empty;
}
