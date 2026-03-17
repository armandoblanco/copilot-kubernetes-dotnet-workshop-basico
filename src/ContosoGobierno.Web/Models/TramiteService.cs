namespace ContosoGobierno.Web.Models;

/// <summary>
/// Servicio que gestiona los trámites ciudadanos en memoria.
/// Los datos se precargan al iniciar la aplicación.
/// </summary>
public class TramiteService
{
    private readonly List<Tramite> _tramites;

    public TramiteService()
    {
        // Datos de ejemplo precargados
        _tramites = new List<Tramite>
        {
            new Tramite
            {
                Id = 1,
                Nombre = "Acta de Nacimiento",
                Categoria = "Registro Civil",
                Descripcion = "Solicitud de copia certificada del acta de nacimiento para trámites oficiales.",
                Requisitos = new List<string>
                {
                    "Identificación oficial vigente (INE/IFE o pasaporte)",
                    "CURP",
                    "Comprobante de domicilio reciente (no mayor a 3 meses)"
                },
                Costo = 150.00m,
                TiempoEstimado = "3 días hábiles"
            },
            new Tramite
            {
                Id = 2,
                Nombre = "Licencia de Conducir",
                Categoria = "Vehículos",
                Descripcion = "Expedición o renovación de licencia de conducir tipo A (automóvil particular).",
                Requisitos = new List<string>
                {
                    "Identificación oficial vigente",
                    "Comprobante de domicilio reciente",
                    "CURP",
                    "Examen médico visual",
                    "Aprobar examen teórico y práctico",
                    "Fotografía tamaño infantil"
                },
                Costo = 850.00m,
                TiempoEstimado = "5 días hábiles"
            },
            new Tramite
            {
                Id = 3,
                Nombre = "Permiso de Construcción",
                Categoria = "Desarrollo Urbano",
                Descripcion = "Autorización para construcción, ampliación o remodelación de inmuebles.",
                Requisitos = new List<string>
                {
                    "Escrituras del predio o título de propiedad",
                    "Planos arquitectónicos firmados por un DRO",
                    "Identificación oficial del propietario",
                    "Comprobante de pago de predial vigente",
                    "Uso de suelo compatible"
                },
                Costo = 2500.00m,
                TiempoEstimado = "15 días hábiles"
            },
            new Tramite
            {
                Id = 4,
                Nombre = "CURP",
                Categoria = "Identificación",
                Descripcion = "Consulta e impresión de la Clave Única de Registro de Población.",
                Requisitos = new List<string>
                {
                    "Acta de nacimiento",
                    "Identificación oficial (si es mayor de edad)"
                },
                Costo = 0.00m,
                TiempoEstimado = "Inmediato"
            }
        };
    }

    /// <summary>
    /// Obtiene todos los trámites disponibles.
    /// </summary>
    public List<Tramite> GetAll() => _tramites;

    /// <summary>
    /// Obtiene un trámite por su identificador.
    /// </summary>
    public Tramite? GetById(int id) => _tramites.FirstOrDefault(t => t.Id == id);

    /// <summary>
    /// Retorna el total de trámites disponibles.
    /// </summary>
    public int Count() => _tramites.Count;
}
