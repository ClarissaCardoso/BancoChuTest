using BancoChu.Application.DTOs.Statements;

namespace BancoChu.Application.Interfaces
{
    public interface IStatementService
    {
        Task<StatementResponse> GetAsync(GetStatementRequest request);
    }
}