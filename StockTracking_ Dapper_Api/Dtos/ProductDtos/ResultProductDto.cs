namespace StockTracking__Dapper_Api.Dtos.ProductDtos
{
    public class ResultProductDto
    {
        public  int  ProductId { get; set; }
        public  string ProductName { get; set; }
        public  int Price  { get; set; }
        public  int Piece { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public string ImageUrl { get; set; }
        public int UnitId { get; set; }
        public int StockId { get; set; }
        public int CategoryId { get; set; }
        public int BrandId { get; set; }
    }
}
