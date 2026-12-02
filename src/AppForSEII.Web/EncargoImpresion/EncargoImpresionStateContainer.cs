using AppForSEII.Web.API;
namespace AppForSEII.Web.EncargoImpresion
// Para Blazor:
{
    public class EncargoImpresionStateContainer
    {
        public EncargoImpresionCreateDTO Encargo { get; private set; } = new EncargoImpresionCreateDTO()
        {
            Lineas = new List<LineaEncargoImpresionCreateDTO>()
        };
    }
}