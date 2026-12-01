namespace Aplicação_SOLID.Interfaces;

    public interface IGeradorDeId<T>
    {
        long ProximoId(IEnumerable<T> entidades);
    }