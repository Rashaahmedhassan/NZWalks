using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZwalks.api.Models.Domain;
using NZwalks.api.Models.DTO;
using NZwalks.api.Repositories;

namespace NZwalks.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IImageRepository imageRepository;

        public ImagesController(IImageRepository imageRepository)
        {
            this.imageRepository = imageRepository;
        }
        [HttpPost]
        [Route("Upload")]
       public async Task<IActionResult> Upload([FromForm] ImageUploadRequestDto request)
        {
            ValidateImageUpload(request);

            if (ModelState.IsValid)
            {
                var ImageDomainModel = new Image
                {
                    File = request.File,
                    FileExtension = Path.GetExtension(request.File.FileName),
                    FileSizeInBytes = request.File.Length,
                    FileName=request.FileName,
                    FileDescription = request.FileDescription
                };

                await imageRepository.Upload(ImageDomainModel);
                return Ok(ImageDomainModel);

               

            }

            return BadRequest(ModelState);
        }

        private void ValidateImageUpload(ImageUploadRequestDto request)
        {
            var allowedExtensions= new string[] { ".jpg",".jpeg",".png"};

            if (!(allowedExtensions.Contains(Path.GetExtension(request.File.FileName))))
            {
                ModelState.AddModelError("file", "Unsupported File Extension");
            }

            if (request.File.Length > 10 * 1024 * 1024)
            {
                ModelState.AddModelError("file","file size more than 10MB, please upload smaller file ");
            }
        }
    }
}
