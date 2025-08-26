namespace RandomAPI.Service.Interfaces
{
    public interface ITimeService
    {
        Task<DateTime> GetCurrentTime();
    }
}
