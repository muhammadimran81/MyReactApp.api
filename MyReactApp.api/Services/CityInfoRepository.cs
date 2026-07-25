using Microsoft.EntityFrameworkCore;
using MyReactApp.api.DBContext;
using MyReactApp.api.Entities;
using System.Threading;

namespace MyReactApp.api.Services
{
    public class CityInfoRepository(CityInfoContext context) : ICityInfoRepository
    {
       public async Task<IEnumerable<City>> GetCitiesAsync()
        {
            return await context.Cities.OrderBy(c => c.Name).ToListAsync();
        }

        public async Task<IEnumerable<City>> GetCitiesReadOnlyAsync() 
        {
            return await context.Cities.AsNoTracking().
                OrderBy(c => c.Name).ToListAsync();
        }

        public async Task<City?> GetCityAsync(int cityId,
        bool includePointsOfInterest)
        {
            if (includePointsOfInterest)
            {
                return await context.Cities.Include(c => c.PointofInterests )
                .Where(p => p.Id == cityId)
                .FirstOrDefaultAsync();
            }

            return await context.Cities
                .Where(p => p.Id == cityId)
                .FirstOrDefaultAsync();
        }

        public async Task<PointOfInterest?> GetPointofInterestForCityAsync(int cityId, int PointOfInterestId)
        {
            return await context.PointsOfInterest
               .Where(p => p.CityId == cityId && p.Id == PointOfInterestId)
               .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<PointOfInterest>> GetPointofInterestForCityAsync(int cityId)
        {
            return await context.PointsOfInterest
                 .Where(p => p.CityId == cityId)
                 .ToListAsync();
        
        }

       

    }
}
