using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Prova.Models;
using Prova.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace Prova.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjetoController : ControllerBase
    {
        private readonly IProjetoRepository _projetoRepository;
        private readonly IVisitaRepository _visitaRepository;

        public ProjetoController(IProjetoRepository projetoRepository, IVisitaRepository visitaRepository)
        {
            _projetoRepository = projetoRepository;
            _visitaRepository = visitaRepository;
        }

        [HttpPost("AdicionarProjeto")]
        public ActionResult AdicionarProjeto(Projeto projeto)
        {
            try
            {
                var context = new ValidationContext(projeto, null, null);
                var results = new List<ValidationResult>();

                if (!Validator.TryValidateObject(projeto, context, results, true))
                    return BadRequest(results);

                if (!_projetoRepository.Adicionar(projeto))
                    return BadRequest($"Já existe projeto com o número {projeto.NumeroProjeto}.");

                return Ok(projeto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("ListarProjetos")]
        public ActionResult ListarProjetos()
        {
            try
            {
                var projetos = _projetoRepository.ListarTodos();
                return Ok(projetos);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("AdicionarVisita")]
        public ActionResult AdicionarVisita(Visita visita)
        {
            try
            {
                var context = new ValidationContext(visita, null, null);
                var results = new List<ValidationResult>();

                if (!Validator.TryValidateObject(visita, context, results, true))
                    return BadRequest(results);

                var projeto = _projetoRepository.BuscarPorNumero(visita.NumeroProjeto);
                if (projeto is null)
                    return BadRequest($"Projeto {visita.NumeroProjeto} não encontrado.");

                var visitaEntity = new Visita
                {
                    RAAluno = visita.RAAluno,
                    DataVisita = visita.DataVisita,
                    NumeroProjeto = visita.NumeroProjeto,
                    Nota = visita.Nota
                };

                _visitaRepository.Adicionar(visitaEntity);
                return Ok(visita);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("ListarVisitasPorProjeto/{numeroProjeto:int}")]
        public ActionResult ListarVisitasPorProjeto(int numeroProjeto)
        {
            try
            {
                var visitas = _visitaRepository.ListarPorProjeto(numeroProjeto);
                if (visitas.Count == 0)
                    return NotFound($"Nenhuma visita encontrada para o projeto {numeroProjeto}.");

                return Ok(visitas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}