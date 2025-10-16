using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using System.IO;
namespace WebApplication1.controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EliminarArchivoController :ControllerBase
    {
        [HttpDelete("EliminarArchivo/{nomarchivo}")]
        public string delete(string nomarchivo)
        {
            string texto = "";
            if (!Directory.Exists("C:\\ArchivosApiTXT"))
            {

                texto = "El directorio no fue creado";



            }
            else
            {
                if (System.IO.File.Exists($"C:\\ArchivosApiTXT\\{nomarchivo}.txt"))
                {
                    System.IO.File.Delete($"C:\\ArchivosApiTXT\\{nomarchivo}.txt");
                    texto = $"El archivo con el nombre {nomarchivo}.txt se elimino correctamente";
                }
                else
                {
                    texto = $"El archivo con el nombre {nomarchivo}.txt no existe dentro del directorio";
                }
            }
            return texto;
        }
    }
}
