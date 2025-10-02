using Prova.Models;

namespace Prova.Services.Interfaces
{
    public interface IVisitaRepository
    {
        void Adicionar(Visita visita);
        public interface IVisitaRepository
        {
            void Adicionar(Visita visita);
            List<Visita> ListarPorProjeto(int numeroProjeto);
        }
        List<Visita> ListarPorProjeto(int numeroProjeto);
    }
}
