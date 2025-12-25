namespace AIN.Core.DTOs.Seeds
{
    public class SubCategorySeedDto
    {
        public required string Name { get; set; }
        public Guid? CategoryId { get; set; }
    }
}
