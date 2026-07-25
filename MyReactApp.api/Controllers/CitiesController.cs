using Microsoft.AspNetCore.Mvc;
using MyReactApp.api.Model;
using MyReactApp.api.Services;
using System.Text.Json;

namespace MyReactApp.api.Controllers
{
    [ApiController]
    [Route("api/cities")]
    public class CitiesController(ICityInfoRepository cityInfoRepository) : Controller
    {

        //[HttpGet()]
        public async Task<ActionResult<IEnumerable<CitywithoutPointsofInterestDto>>> GetCities()
        {           

            //var cityEntities = await cityInfoRepository.GetCitiesAsync();
            var cityEntities = await cityInfoRepository.GetCitiesReadOnlyAsync();
           
            var results = new List<CitywithoutPointsofInterestDto>();

            foreach (var cityEntity in cityEntities) {
                results.Add(new CitywithoutPointsofInterestDto
                {
                    Id = cityEntity.Id,
                    Description = cityEntity.Description,
                    Name = cityEntity.Name
                });
            }
            return Ok(results);
        }

        //[HttpGet("{id}")]
        //public async Task<IActionResult> GetCity(int id,
        //bool includePointsOfInterest = false,
        //CancellationToken cancellationToken = default)
        //{
        //    var city = await cityInfoRepository.GetCityAsync(id,
        //        includePointsOfInterest,
        //        cancellationToken);

        //    if (city == null)
        //    {
        //        return NotFound();
        //    }

        //    if (includePointsOfInterest)
        //    {
        //        return Ok(mapper.Map<CityDto>(city));
        //    }

        //    return Ok(mapper.Map<CityWithoutPointsOfInterestDto>(city));
        //}
    }
}
