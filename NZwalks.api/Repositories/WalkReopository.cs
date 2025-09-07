using Microsoft.EntityFrameworkCore;
using NZwalks.api.Data;
using NZwalks.api.Models.Domain;

namespace NZwalks.api.Repositories
{
    public class WalkReopository : IWalkRepository
    {
        private readonly NZWalksDbContext dbcontext;

        public WalkReopository(NZWalksDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }
        public async Task<Walk> CreateAsync(Walk walk)
        {
            var Walk=await dbcontext.walks.AddAsync(walk);
           await dbcontext.SaveChangesAsync();
            return walk;
        }

        public async Task<Walk?> DeleteAsync(Guid id)
        {
            var Walk = dbcontext.walks.FirstOrDefault(x => x.Id == id);

            if(Walk == null) return null;

            dbcontext.walks.Remove(Walk);
          await dbcontext.SaveChangesAsync();
            return Walk;

        }

        public async Task<List<Walk>> GetAllAsync(string? FilterOn=null , string? FilterQuery=null , string?SortBy=null, bool  IsAccending=true , int PageNumber=1 , int PageSize=1000)
        {
            var walks= dbcontext.walks.Include("Region").Include("Difficulty").AsQueryable();

            // filtering
            if (string.IsNullOrWhiteSpace(FilterOn)==false && string.IsNullOrWhiteSpace(FilterQuery)==false)
            {
                if(FilterOn.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    walks=walks.Where(x=>x.Name.Contains(FilterQuery)); 
                }
            }

            // sorting
            if(string.IsNullOrWhiteSpace(SortBy)==false)
            {
                if (SortBy.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    walks = IsAccending ? walks.OrderBy(x => x.Name) : walks.OrderByDescending(x => x.Name);
                }
                else if (SortBy.Equals("Length", StringComparison.OrdinalIgnoreCase))
                {
                    walks= IsAccending? walks.OrderBy(x => x.LengthInKm) : walks.OrderByDescending(x=>x.LengthInKm);
                }
            }

            // pagination
            var skipresult = (PageNumber - 1) * PageSize;


            return await walks.Skip(skipresult).Take(PageSize).ToListAsync();

        }

        public async Task<Walk?> GetByIdAsync(Guid id)
        {
            var Walk= await dbcontext.walks.Include("Region").Include("Difficulty").FirstOrDefaultAsync(x => x.Id==id);

            if (Walk == null)
               return null;
            
            return Walk;
        }

        public async Task<Walk?> UpdateAsync(Guid id, Walk walk)
        {
            var oldWalk=await dbcontext.walks.Include("Region").Include("Difficulty").FirstOrDefaultAsync(x => x.Id==id);

            if (oldWalk == null)
                return null;

            oldWalk.Description=walk.Description;
            oldWalk.Name=walk.Name;
            oldWalk.LengthInKm=walk.LengthInKm;
            oldWalk.WalkImageUrl=walk.WalkImageUrl;
            oldWalk.Region=walk.Region;
            oldWalk.Difficulty=walk.Difficulty;

            await dbcontext.SaveChangesAsync();
            return oldWalk;
        }
    }
}
