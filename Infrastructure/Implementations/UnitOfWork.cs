using Application.Abstractions.Interfaces;
using Application.Exceptions;
using Domain.Abstractions;
using Infrastructure.Data;
using Infrastructure.Extensions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Implementations;

internal class UnitOfWork(AppDbContext appDbContext, ILogger<IUnitOfWork> logger) : IUnitOfWork
{
    public async Task<Result> ExecuteInTransactionAsync(Func<CancellationToken, Task<Result>> func, CancellationToken cancellationToken)
    {
        await using var transaction = await appDbContext.Database.BeginTransactionAsync(cancellationToken);

        var result = await func(cancellationToken);

        if (result.IsSuccess)
            await transaction.CommitAsync(cancellationToken);

        return result;
    }
    
    public async Task<Result<T>> ExecuteInTransactionAsync<T>(Func<CancellationToken, Task<Result<T>>> func, CancellationToken cancellationToken)
    {
        await using var transaction = await appDbContext.Database.BeginTransactionAsync(cancellationToken);

        var result = await func(cancellationToken);

        if (result.IsSuccess)
            await transaction.CommitAsync(cancellationToken);

        return result;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await appDbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException e) when (e.InnerException is SqlException sqlEx && (sqlEx.Number == 2601 || sqlEx.Number == 2627)) // SQL Server unique violation error codes
        {
            logger.LogError(sqlEx, "A unique constraint violation occurred while saving changes to the database.");

            var duplicationInfo = SqlExceptionParser.ParseDuplication(sqlEx.Message, sqlEx.Number);

            if (duplicationInfo is not null)
                throw new DuplicationException(duplicationInfo.Table, duplicationInfo.Column, duplicationInfo.Index);

            throw;
        }
    }
}
