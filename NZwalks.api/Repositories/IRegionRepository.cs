using Microsoft.EntityFrameworkCore.Update.Internal;
using NZwalks.api.Models.Domain;
using System.Runtime.InteropServices;

namespace NZwalks.api.Repositories
{
    public interface IRegionRepository
    {
         Task<List<Region>>GetAllasync();
         Task<Region?> GetByIdAsync(Guid id);

         Task<Region>CreateAsync(Region region);

       Task<Region?>UpdateAsync(Guid id,Region region);

        Task<Region?> DeleteAsync(Guid id);

    }
}