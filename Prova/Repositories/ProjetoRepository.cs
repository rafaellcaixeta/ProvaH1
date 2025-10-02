using System.Collections.Generic;
using System.Linq;
using Prova.Models;
using Prova.Repositories.Interfaces;

namespace Prova.Repositories
{
    public class ProjetoRepository : IProjetoRepository
    {
        private readonly List<Projeto> _projetos = new();

        public bool Adicionar(Projeto projeto)
        {
            if (_projetos.Any(p => p.NumeroProjeto == projeto.NumeroProjeto))
                return false;

            _projetos.Add(projeto);
            return true;
        }

        public List<Projeto> ListarTodos() => _projetos;

        public Projeto? BuscarPorNumero(int numero) =>
            _projetos.FirstOrDefault(p => p.NumeroProjeto == numero);
    }
}

namespace Prova.Repositories.Interfaces
{
    public interface IProjetoRepository
    {
        bool Adicionar(Prova.Models.Projeto projeto);
        System.Collections.Generic.List<Prova.Models.Projeto> ListarTodos();
        Prova.Models.Projeto? BuscarPorNumero(int numero);
    }
}
