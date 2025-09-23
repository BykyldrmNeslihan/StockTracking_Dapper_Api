using StockTracking__Dapper_Api.Dtos.CategoryDtos;

namespace StockTracking__Dapper_Api.Repositories
{
    public interface ICategoryRepository
    {
        Task<List<ResultCategoryDto>> GetAllCategoryAsync();
        void CreateCategory(CreateCategoryDto categoryDto);
        void DeleteCategory(int id);
        void UpdateCategory(UpdateCategoryDto categoryDto);
        
    }


}
