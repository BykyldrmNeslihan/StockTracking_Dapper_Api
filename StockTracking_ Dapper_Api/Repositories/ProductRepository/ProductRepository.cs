using Dapper;
using StockTracking__Dapper_Api.Dtos.CategoryDtos;
using StockTracking__Dapper_Api.Dtos.ProductDtos;
using StockTracking__Dapper_Api.Models.DapperContext;

namespace StockTracking__Dapper_Api.Repositories.ProductRepository
{
    public class ProductRepository : IProductRepository
    {
        private readonly Context _context;
        public ProductRepository(Context context)
        {
            _context = context;
        }
        public async Task<List<ResultProductDto>> GetAllProductAsync()
        {
            string query = " Select * From Product";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultProductDto>(query);
                return values.ToList();
            }
        }

        public async Task<List<ResultProductWithCategoryDto>> GetAllProductWithCategoryAsync()
        {
            string query = @"
                SELECT p.ProductId,
                       p.ProductName,
                       p.Price,
                       p.Piece,
                       p.IsActive,
                       c.CategoryName
                FROM Product p
                INNER JOIN Category c ON p.CategoryId = c.CategoryId";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultProductWithCategoryDto>(query);
                return values.ToList();
            }
        }
    }
}
