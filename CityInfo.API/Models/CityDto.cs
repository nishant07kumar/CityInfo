namespace CityInfo.API.Models
{
    public class CityDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int NumberofPointsofIntrest
        {
            get
            {
                return PointsofInterest.Count;
            }
        }

        public ICollection<PointOfInterestDto> PointsofInterest { get; set; } = new List<PointOfInterestDto>();
    }
}
