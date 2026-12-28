namespace MYAcademy_AirbnbProject.Dtos.AmenityDtos
{
    public class UpdateAmenityDto
    {
        public string AmenityId { get; set; }
        public string AmenityName { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public bool IsActive { get; set; }
    }
}
