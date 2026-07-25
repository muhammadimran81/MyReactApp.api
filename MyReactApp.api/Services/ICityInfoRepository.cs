using MyReactApp.api.Entities;

namespace MyReactApp.api.Services
{
    public interface ICityInfoRepository
    {
        Task<IEnumerable<City>> GetCitiesAsync();

        Task<IEnumerable<City>> GetCitiesReadOnlyAsync();

        Task<City?> GetCityAsync(int CityId,
        bool includePointsOfInterest);

        Task<IEnumerable<PointOfInterest>> GetPointofInterestForCityAsync(int CityId);

        Task<PointOfInterest?> GetPointofInterestForCityAsync(int CityId,
        int includePointsOfInterest);
    }
}
