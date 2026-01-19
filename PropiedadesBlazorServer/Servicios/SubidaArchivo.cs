using Microsoft.AspNetCore.Components.Forms;

namespace PropiedadesBlazorServer.Servicios
{
    public class SubidaArchivo : ISubidaArchivo
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IConfiguration _configuration;

        public SubidaArchivo(IWebHostEnvironment webHostEnvironment, IConfiguration configuration)
        {
            _webHostEnvironment = webHostEnvironment;
            _configuration = configuration;
        }

        public bool BorrarArchivo(string nombreArchivo)
        {
            try
            {
                var path = Path.Combine(_webHostEnvironment.WebRootPath, nombreArchivo);
                if(File.Exists(path))
                {
                    File.Delete(path);
                    return true;
                }
                return false;
            }
            catch
            {

                throw;
            }
        }

        public async Task<string> SubirArchivo(IBrowserFile archivo)
        {
            try
            {
                var extension = Path.GetExtension(archivo.Name);
                var fileName = $"{ Guid.NewGuid()}{extension}";
                var folderDirectory = Path.Combine(_webHostEnvironment.WebRootPath, "lib", "ImagenesPropiedades");

                if (!Directory.Exists(folderDirectory))
                    Directory.CreateDirectory(folderDirectory);

                var path = Path.Combine(folderDirectory, fileName);

                await using var fs = new FileStream(path, FileMode.Create);
                await archivo.OpenReadStream().CopyToAsync(fs);

                var url = $"{_configuration.GetValue<string>("ServerUrl")}";
                var fullPath = $"{url}lib/ImagenesPropiedades/{fileName}";
                return fullPath;
            }
            catch
            {

                throw;
            }
        }
    }
}
