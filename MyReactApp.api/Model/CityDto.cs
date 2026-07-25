namespace MyReactApp.api.Model
{
    public class CityDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int NumberOfPointsOfInterest => PointsOfInterest.Count;
        public ICollection<PointofInterestDto> PointsOfInterest { get; set; } = [];
    }
}
