using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Update.Internal;
using NZwalks.api.CustomActionfilter;
using NZwalks.api.Data;
using NZwalks.api.Models.Domain;
using NZwalks.api.Models.DTO;
using NZwalks.api.Repositories;
using System.Text.Json;

namespace NZwalks.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class RegionController : ControllerBase
    {
        private readonly NZWalksDbContext dbcontext;
        private readonly IRegionRepository regionRepository;
        private readonly IMapper mapper;
        private readonly ILogger<RegionController> logger;

        public RegionController(NZWalksDbContext dbcontext,IRegionRepository regionRepository, IMapper mapper,
            ILogger<RegionController> logger)
        {
            this.dbcontext = dbcontext;
            this.regionRepository = regionRepository;
            this.mapper = mapper;
            this.logger = logger;
        }

        [HttpGet]
        //[Authorize(Roles="Reader")]
        public async Task<IActionResult> GetAll()
        {
            logger.LogInformation("GetAllRegioin Action method was Invoked");

            var regionsDomaain = await regionRepository.GetAllasync();

            #region map domain models to dto without automapper
            //map domain models to dto 

            //var regionDto = new List<RegionDTO>();
            //foreach (var region in allregions)
            //{
            //    regionDto.Add(new RegionDTO()
            //    {
            //        Id = region.Id,
            //        Name = region.Name,
            //        Code = region.Code,
            //        RegionImageUrl = region.RegionImageUrl

            //    });
            //}
            //change mapping to use Automapper
            //var regionDto= mapper.Map<List<Region>>(allregions);
            // return Ok(regionDto); 
            #endregion

          logger.LogInformation($"Finished GetAllRegion Action method with data {JsonSerializer.Serialize(regionsDomaain)}");

            return Ok(mapper.Map<List<RegionDTO>>(regionsDomaain));

        }

        [HttpGet]
        [Route("{id:Guid}")]
        //[Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var region =await regionRepository.GetByIdAsync(id);

            if (region == null)
            {
                return NotFound();
            }
            //map region domain model to region dto

            return Ok(mapper.Map<RegionDTO>(region));
        }

        [HttpPost]
        [ValidateModelAttribute]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> Create ([FromBody] AddRegionRequestDto addRegionRequestDto)
        {
            
                //map or convert DTO to domain model
                var regionDomainModel = mapper.Map<Region>(addRegionRequestDto);

                regionDomainModel = await regionRepository.CreateAsync(regionDomainModel);

                //map domain model back to dto
                var regionDto = mapper.Map<RegionDTO>(regionDomainModel);

                return CreatedAtAction(nameof(GetById), new { id = regionDomainModel.Id }, regionDto);
          

        }
        [HttpPut]
        [Route("{id:guid}")]
        //[ValidateModelAttribute]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> Update([FromRoute]Guid id,[FromBody] UpdateRegionRequsetDto updateRegionRequsetDto)
        {
            
                //map dto to domain model

                var regiondomainmodel = mapper.Map<Region>(updateRegionRequsetDto);


                regiondomainmodel = await regionRepository.UpdateAsync(id, regiondomainmodel);

                if (regiondomainmodel == null)
                {
                    return NotFound();
                }

                var regionDto = mapper.Map<RegionDTO>(regiondomainmodel);

                return Ok(regionDto);

        }
        [HttpDelete]
        [Route("{id:Guid}")]
        //[Authorize(Roles = "Writer,Reader")]
        public async Task<IActionResult> Delete([FromRoute]Guid id)
        {
            var regiondomainmodel =await regionRepository.DeleteAsync(id);

            if(regiondomainmodel == null)
                return NotFound();
       
            return Ok(mapper.Map<RegionDTO>(regiondomainmodel));
        }
    }
}
