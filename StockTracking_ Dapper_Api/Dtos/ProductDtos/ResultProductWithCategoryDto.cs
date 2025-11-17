namespace StockTracking__Dapper_Api.Dtos.ProductDtos
{
    public class ResultProductWithCategoryDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Price { get; set; }
        public int Piece { get; set; }
        public bool IsActive { get; set; }
        public string  CategoryName { get; set; }
    }
}
