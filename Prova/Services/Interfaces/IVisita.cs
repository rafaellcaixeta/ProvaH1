using Prova.Models;

namespace Prova.Services.Interfaces
{
    public interface IVisita
    {
            Visita Adicionar(Visita visita);
            List<Visita> ListarPorProjeto(int numeroProjeto);
    }
}
