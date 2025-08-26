using RandomAPI.Models;

namespace RandomAPI.Repository.Interface
{
    public interface IMyTestRepository
    {
        Task<List<MyTableTestModel>> GetAllAsync();
    }
}
