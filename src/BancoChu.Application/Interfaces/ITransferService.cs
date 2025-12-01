using BancoChu.Application.DTOs.Transfers;

namespace BancoChu.Application.Interfaces;

public interface ITransferService
{
    Task<CreateTransferResponse> CreateAsync(CreateTransferRequest request);
}