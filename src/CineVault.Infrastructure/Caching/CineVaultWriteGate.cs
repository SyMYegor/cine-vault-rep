using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using CineVault.Application.Interfaces;

namespace CineVault.Infrastructure.Caching;

// ЛР12, завдання 4-7. Послідовна перевірка й запис залежних даних у базу InMemory. Єгор Садковий.
public sealed class CineVaultWriteGate : ICineVaultWriteGate, IDisposable
{
    private readonly SemaphoreSlim gate = new(1);

    public async Task<T> RunAsync<T>(Func<Task<T>> action, CancellationToken cancellationToken)
    {
        await gate.WaitAsync(cancellationToken);
        try
        {
            return await action();
        }
        finally
        {
            gate.Release();
        }
    }

    public void Dispose() => gate.Dispose();
}
