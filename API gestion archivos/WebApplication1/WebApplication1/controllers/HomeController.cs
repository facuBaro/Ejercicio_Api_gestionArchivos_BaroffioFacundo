using Microsoft.AspNetCore.Mvc;
using System.IO;
namespace WebApplication1.controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HomeController : ControllerBase
    {
        [HttpPost("CrearArchivo/{nomarchivo}")]
        public string post (string nomarchivo)
        {
            string texto="";
            //Estoy analizando si existe la carpeta en disco C.
            if (!Directory.Exists("C:\\ArchivosApiTXT")) {

                Directory.CreateDirectory("C:\\ArchivosApiTXT");
                Console.WriteLine("Carpeta creada en disco c");
               
                
            
            }
            //Analizar si el archivo existe en la carpeta.
            if (System.IO.File.Exists($"C:\\ArchivosApiTXT\\{nomarchivo}.txt"))
            {
               texto= $"El archivo con el nombre {nomarchivo}.txt ya existe";
            }
            else
            {
                //Creo el archivo
                System.IO.File.Create($"C:\\ArchivosApiTXT\\{nomarchivo}.txt");
                texto = $"El archivo {nomarchivo}.txt fue creado con exito";

            }
            return texto;
        }
    }
}
