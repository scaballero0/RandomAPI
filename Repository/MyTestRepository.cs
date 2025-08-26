using Microsoft.EntityFrameworkCore;
using RandomAPI.Models;
using RandomAPI.Repository.Interface;

namespace RandomAPI.Repository
{
    public class MyTestRepository : IMyTestRepository
    {
        private readonly MyDbContext _context;
        public MyTestRepository(MyDbContext context)
        {
            _context = context;
        }

        // Example method to get all records from MyTableTestModel
        public async Task<List<MyTableTestModel>> GetAllAsync()
        {
            try
            {
                return await _context.MyTableTest.ToListAsync();

            } 
            catch (Exception e)
            {
                throw;
            }
        }

    }
}
