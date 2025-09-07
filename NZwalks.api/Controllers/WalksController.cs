using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZwalks.api.CustomActionfilter;
using NZwalks.api.Models.Domain;
using NZwalks.api.Models.DTO;
using NZwalks.api.Repositories;

namespace NZwalks.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalksController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IWalkRepository walkRepository;

        public WalksController(IMapper mapper,IWalkRepository walkRepository)
        {
            this.mapper = mapper;
            this.walkRepository = walkRepository;
        }
        [HttpPost]
        [ValidateModelAttribute]
        public async Task<IActionResult> Create([FromBody]AddWalkRequestDto addWalkRequestDto)
        {
            
                var WalkDomainModel = mapper.Map<Walk>(addWalkRequestDto);
                WalkDomainModel = await walkRepository.CreateAsync(WalkDomainModel);

                var walkdto = mapper.Map<WalkDto>(WalkDomainModel);

                return Ok(walkdto);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? FilterOn,[FromQuery] string? FilterQuery,[FromQuery] string ? SortBy ,[FromQuery] bool IsAccending , [FromQuery] int PageNumber=1 , [FromQuery] int  PageSize=1000)
        {
            var WalkDomainModel= await walkRepository.GetAllAsync(FilterOn,FilterQuery,SortBy, IsAccending,PageNumber,PageSize);
            return Ok(mapper.Map<List<WalkDto>>(WalkDomainModel));    
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute]Guid id)
        {
            var WalkDomainModel=await walkRepository.GetByIdAsync(id);

            if(WalkDomainModel == null)
                return NotFound();

            return Ok(mapper.Map<WalkDto>(WalkDomainModel));
        }

        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModelAttribute]
        public async Task<IActionResult> Update ([FromRoute]Guid id ,[FromBody] UpdateWalkRequestDto updateWalkRequestDto)
        {
            
                var WalkDomainModel = mapper.Map<Walk>(updateWalkRequestDto);

                WalkDomainModel = await walkRepository.UpdateAsync(id, WalkDomainModel);

                if (WalkDomainModel == null)
                    return NotFound();

                return Ok(mapper.Map<WalkDto>(WalkDomainModel));

        }

        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute]Guid id)
        {
            var WalkDomainModel=await walkRepository.DeleteAsync(id);

            if (WalkDomainModel == null)
                return NotFound();

            return Ok(mapper.Map<WalkDto>(WalkDomainModel));


        }
    }
}
