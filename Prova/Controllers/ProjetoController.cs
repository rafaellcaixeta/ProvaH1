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
        private readonly IProjeto _projetoService;
        private readonly IVisita _visitaService;

        public ProjetoController(IProjeto projetoService, IVisita visitaService)
        {
            _projetoService = projetoService;
            _visitaService = visitaService;
        }

        [HttpPost("AdicionarProjeto")]
        public ActionResult AdicionarProjeto(Projeto projeto)
        {
            try
            {
                var novoprojeto = _projetoService.Adicionar(projeto);


                return Ok($"Projeto número {novoprojeto.NumeroProjeto} adicionado com sucesso!");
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
                var projetos = _projetoService.ListarTodos();
                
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
                var novavisita = _visitaService.Adicionar(visita);
                return Ok(novavisita);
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
                var visitas = _visitaService.ListarPorProjeto(numeroProjeto);
                return Ok(visitas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}