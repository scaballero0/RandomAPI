using RandomAPI.Repository.Interface;
using RandomAPI.Service.Interfaces;

namespace RandomAPI.Service
{
    public class TimeService : ITimeService
    {
        private readonly IMyTestRepository _myTestRepository;

        public TimeService(IMyTestRepository myTestRepository) {
            _myTestRepository = myTestRepository;
        }

        public async Task<DateTime> GetCurrentTime()
        {
            var kek = await _myTestRepository.GetAllAsync();
            return DateTime.UtcNow;
        }
    }
}
