using Prova.Models;

namespace Prova.Services.Interfaces
{
    public interface IProjetoRepository
    {
        bool Adicionar(Projeto projeto);
        List<Projeto> ListarTodos();
        Projeto? BuscarPorNumero(int numero);
    }
}
