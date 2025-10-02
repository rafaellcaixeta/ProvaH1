using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Prova;
using Prova.Models;
using Prova.Services.Interfaces;

namespace Prova.Repositories
{
    public class VisitaRepository : IVisitaRepository
    {
        private readonly List<Visita> _visitas = new();

        public void Adicionar(Visita visita)
        {
            _visitas.Add(visita);
        }

        public interface IVisitaRepository
        {
            Visita Get(int id);
            List<Visita> ListarPorProjeto(int numeroProjeto);
        }

        public List<Visita> ListarPorProjeto(int numeroProjeto) =>
            _visitas.Where(v => v.NumeroProjeto == numeroProjeto).ToList();
    }
}

