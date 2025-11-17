namespace StockTracking__Dapper_Api.Dtos.CategoryDtos
{
    public class GetByIDCategoryDto
    {
        public int CategoryId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public string CategoryName { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public int UstId { get; set; }
    }
}
