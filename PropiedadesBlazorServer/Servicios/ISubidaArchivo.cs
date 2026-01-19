using Microsoft.AspNetCore.Components.Forms;

namespace PropiedadesBlazorServer.Servicios
{
    public interface ISubidaArchivo
    {
        Task<string> SubirArchivo(IBrowserFile archivo);
        bool BorrarArchivo(string nombreArchivo);
    }
}
