using Aplicação_SOLID.Interfaces;

namespace Aplicação_SOLID.Services;

public sealed class GeradorDeId<T> : IGeradorDeId<T>
{
    private readonly Func<T, long?> _obterId;

    public GeradorDeId(Func<T, long?> obterId)
    {
        _obterId = obterId;
    }

    public long ProximoId(IEnumerable<T> entidades)
    {
        long maiorId = entidades
            .Select(_obterId)
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .DefaultIfEmpty(0)
            .Max();

        return checked(maiorId + 1);
    }
}