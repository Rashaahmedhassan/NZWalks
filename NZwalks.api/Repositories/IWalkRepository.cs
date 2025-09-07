using NZwalks.api.Models.Domain;

namespace NZwalks.api.Repositories
{
    public interface IWalkRepository
    {
       Task<Walk>CreateAsync(Walk walk);
       Task<List<Walk>> GetAllAsync(string? FilterOn=null, string? FilterQuery=null, string? SoryBy=null , bool IsAccending=true , int PageNumber=1 , int PageSize=1000);
       Task<Walk?>GetByIdAsync(Guid id);

       Task<Walk?>UpdateAsync(Guid id , Walk walk);

       Task<Walk?>DeleteAsync(Guid id);
    }
}
