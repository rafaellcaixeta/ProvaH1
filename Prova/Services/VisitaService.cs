using Prova.Models;
using Prova.Repositories;
using Prova.Services.Interfaces;

namespace Prova.Services
{
    public class VisitaService : IVisita
    {
        private readonly VisitaRepository _visitaRepository;
        private readonly ProjetoRepository _projetoRepository;

        public VisitaService(VisitaRepository visitaRepository, ProjetoRepository projetoRepository)
        {
            _visitaRepository = visitaRepository;
            _projetoRepository = projetoRepository;
        }

        public Visita Adicionar(Visita visita)
        {
            var projeto = _projetoRepository.BuscarPorNumero(visita.NumeroProjeto);
            if (projeto is null)
                throw new Exception($"Projeto {visita.NumeroProjeto} não encontrado.");

            visita.DataVisita = DateTime.Now;
            _visitaRepository.Adicionar(visita);
           
            return visita;
        }

        public List<Visita> ListarPorProjeto(int numeroProjeto)
        {
            var projeto = _projetoRepository.BuscarPorNumero(numeroProjeto);
            if (projeto is null)
                throw new Exception($"Projeto {numeroProjeto} não encontrado.");

            var visitas = _visitaRepository.ListarPorProjeto(projeto.NumeroProjeto);
            return visitas;
        }
    }
}
