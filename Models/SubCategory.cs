using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace test_app.Models
{
    public class SubCategory
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]

        public string? Id { get; set; }
        public string? CategoryId { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public int DisplayOrder { set; get; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string? CategoryName { get; set; }
        public string? CategorySlug { get; set; }
    }

    public class SubCategoryDto
    {
        public string? Id { get; set; }
        public string? CategoryId { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public int DisplayOrder { set; get; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string? CategoryName { get; set; }
        public string? CategorySlug { get; set; }
    }

    public class CreateSubCategoryDto
    {
        public string? CategoryId { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public int DisplayOrder { set; get; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateSubCategoryDto
    {
        public string? CategoryId { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public int DisplayOrder { set; get; }
        public bool IsActive { get; set; } = true;
    }
}
