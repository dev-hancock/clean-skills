using System;
using System.Threading;
using System.Threading.Tasks;

namespace ReviewFixture;

public interface IConnection : IDisposable
{
    Task RunAsync(CancellationToken cancellationToken);
}

public interface IConnectionFactory
{
    IConnection Connect();
}

public sealed class RetrySupervisor(IConnectionFactory factory, TimeProvider time)
{
    // The connection remains owned by the attempt until the retry wait finishes.
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            using var connection = factory.Connect();
            await connection.RunAsync(cancellationToken);

            if (!cancellationToken.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromSeconds(2), time, cancellationToken);
            }
        }
    }
}
