using System.Collections.Generic;
using System.Linq;
using Prova.Models;


namespace Prova.Repositories
{
    public class ProjetoRepository
    {
        private readonly List<Projeto> _projetos;

        public ProjetoRepository(List<Projeto> projetos)
        {
            _projetos = projetos;
        }

        public bool Adicionar(Projeto projeto)
        {
            _projetos.Add(projeto);
            return true;
        }

        public List<Projeto> ListarTodos()
        {
            return _projetos.ToList();
        }
        public Projeto? BuscarPorNumero(int numero)
        {
           return _projetos.FirstOrDefault(p => p.NumeroProjeto == numero);
        }    
    }
}
