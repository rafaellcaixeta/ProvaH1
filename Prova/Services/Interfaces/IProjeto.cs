using Prova.Models;

namespace Prova.Services.Interfaces
{
    public interface IProjeto
    {
        Projeto Adicionar(Projeto projeto);
        List<Projeto> ListarTodos();
        Projeto? BuscarPorNumero(int numero);
    }
}
