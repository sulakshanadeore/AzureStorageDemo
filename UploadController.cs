using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AzureStorageDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private IConfiguration _config;
        public UploadController(IConfiguration config)
        {
            _config=config;
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            //Read the configuration
            var cnstring = _config["BlobStorage:ConnectionString"];
            var containername = _config["BlobStorage:ContainerName"];

            //Connect to Container
            var containerClient = new BlobContainerClient(cnstring, containername);
            //Create blob file
            var blobclient = containerClient.GetBlobClient(file.FileName);
            //Upload file
            using var stream = file.OpenReadStream();
            await blobclient.UploadAsync(stream,overwrite:true);
            return Ok("file uploaded successfully..");

            //BlobContainerClient-Connects to azure container
            //GetBlobClient---Create file reference
            //UploadAsync----Upload file to Azure
            //IFormFile----File from HttpRequest

        }
    }
}
