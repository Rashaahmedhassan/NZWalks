using Microsoft.EntityFrameworkCore;
using NZwalks.api.Data;
using NZwalks.api.Models.Domain;

namespace NZwalks.api.Repositories
{
    public class RegionRepository : IRegionRepository
    {
        private readonly NZWalksDbContext dbcontext;

        public RegionRepository(NZWalksDbContext dbcontext )
        {
            this.dbcontext = dbcontext;
        }

        public async Task<Region> CreateAsync(Region region)
        {
            await dbcontext.regions.AddAsync(region);
            await dbcontext.SaveChangesAsync();
            return region;
        }

        public async Task<Region?> DeleteAsync(Guid id)
        {
            var region = await dbcontext.regions.FirstOrDefaultAsync(x =>x.Id==id);
            if (region == null)
            {
                return null;
            }
             dbcontext.regions.Remove(region);
             await dbcontext.SaveChangesAsync();
             return region;
        }

        public async Task<List<Region>> GetAllasync()
        {
            var regions =await dbcontext.regions.ToListAsync();
            return regions;
        }

        public async Task<Region?> GetByIdAsync(Guid id)
        {
            return await dbcontext.regions.SingleOrDefaultAsync(z=>z.Id==id);
        
        }

        public async Task<Region?> UpdateAsync(Guid id, Region region)
        {
         var oldRegion =await dbcontext.regions.FirstOrDefaultAsync(x=>x.Id==id);
            if (oldRegion == null)
            {
                return null;
               
            }
                oldRegion.Name = region.Name;
                oldRegion.Code = region.Code;
                oldRegion.RegionImageUrl = region.RegionImageUrl;

               await dbcontext.SaveChangesAsync();
              return oldRegion;



            
        }
    }
}
