
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MYAcademy_AirbnbProject.Entities
{
    public class District
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string DistrictId { get; set; }

        public string DistrictName { get; set; }
        public string CityId { get; set; }
        public string Description { get; set; }
        public string ShortDescription { get; set; }
        public string ImageUrl { get; set; }

        public string TransportInfo { get; set; }
        public double DistanceToCenter { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public List<string> Highlights { get; set; } = new();

        public string CardColor { get; set; } = "#C68A2D";

        public bool IsActive { get; set; } = true;
        public bool IsFeatured { get; set; } = false;
        public int FeaturedOrder { get; set; } = 0;
    }
}
