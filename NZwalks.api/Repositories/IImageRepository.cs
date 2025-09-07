using NZwalks.api.Models.Domain;
using System.Net;

namespace NZwalks.api.Repositories
{
    public interface IImageRepository
    {
       Task<Image>Upload(Image image);
    }
}
