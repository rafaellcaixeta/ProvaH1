using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Prova;
using Prova.Models;

namespace Prova.Repositories
{
    public class VisitaRepository
    {
        private readonly List<Visita> _visitas;
        

        public VisitaRepository(List<Visita> visita)
        {
            _visitas = visita;
            
        }

        public void Adicionar(Visita visita)
        {
            _visitas.Add(visita);
        }

        public List<Visita> ListarPorProjeto(int numeroProjeto)
        {
            return _visitas.Where(v => v.NumeroProjeto == numeroProjeto).ToList();
        }
    }
}

