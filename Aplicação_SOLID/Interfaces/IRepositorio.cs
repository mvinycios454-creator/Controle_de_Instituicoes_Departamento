using Aplicação_SOLID.Interfaces;

namespace Aplicação_SOLID.Interfaces;

public interface IRepositorio<T> :
    ILeituraRepository<T>,
    IEscritaRepository<T>
{
}