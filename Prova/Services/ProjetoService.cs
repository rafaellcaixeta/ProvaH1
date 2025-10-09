using Prova.Models;
using Prova.Repositories;
using Prova.Services.Interfaces;

namespace Prova.Services
{
    public class ProjetoService : IProjeto
    {
        private readonly ProjetoRepository _projetoRepository;

        public ProjetoService(ProjetoRepository projetoRepository)
        {
            _projetoRepository = projetoRepository;
        }

        public Projeto Adicionar(Projeto projeto)
        {
            var existingProject = _projetoRepository.BuscarPorNumero(projeto.NumeroProjeto);
            
            if (existingProject is not null) 
                throw new Exception($"Já existe projeto com o número {projeto.NumeroProjeto}.");

            _projetoRepository.Adicionar(projeto);
            
            return projeto;
        }

        public Projeto? BuscarPorNumero(int numero)
        {
            var projeto = _projetoRepository.BuscarPorNumero(numero);

            if (projeto is null)
                throw new Exception($"Projeto com o número {numero} não encontrado.");

            return projeto;
        }

        public List<Projeto> ListarTodos()
        {
            var projetos = _projetoRepository.ListarTodos();
            
            if (projetos is null || !projetos.Any())
                throw new Exception("Nenhum projeto encontrado.");

            return projetos;
        }
    }
}
