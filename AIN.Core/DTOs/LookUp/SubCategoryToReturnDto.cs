namespace AIN.Core.DTOs.LookUp
{
    public class SubCategoryToReturnDto
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public Guid CategoryId { get; set; }
        public required string Category { get; set; }
    }
}
