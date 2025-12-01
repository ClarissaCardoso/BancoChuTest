namespace BancoChu.Application.Interfaces
{
    public interface IWorkingDayProvider
    {
        Task<bool> IsWorkingDayAsync(DateTime date);
    }
}