using AxoMotor.Edge.Data;

namespace AxoMotor.Edge.Services;

public class PositionService(AxoMotorContext context)
{
    public async Task<Position[]> GetPositionsAsync(
        DateTimeOffset? from = null,
        DateTimeOffset? to = null,
        CancellationToken cancellationToken = default
    )
    {
        var enumerable = context.Positions
            .OrderByDescending(x => x.RegisteredAt)
            .ToAsyncEnumerable();

        if (from.HasValue)
            enumerable = enumerable.Where(x => x.RegisteredAt >= from);
        if (to.HasValue)
            enumerable = enumerable.Where(x => x.RegisteredAt <= to);

        return await enumerable.ToArrayAsync(cancellationToken);
    }
}
