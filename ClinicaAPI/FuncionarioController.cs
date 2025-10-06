using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINAPP.ClinicaContext;
using CLINAPP.ClinicaDomain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediatR;
using CLINAPP.ClinicaAplication.Commands;
using Microsoft.AspNetCore.Http.HttpResults;
using CLINAPP.ClinicaAplication.Queries;
namespace CLINAPP.ClinicaAPI
{ [ApiController]
    [Route("api[controller]")]
    public class FuncionarioController : ControllerBase
    {
        private readonly Mediator _mediator;
        public FuncionarioController(Mediator mediator )
        {
            _mediator = mediator;
        }
        [HttpGet("pessoa/{id}")]
        public async Task<IActionResult> FuncionarioGetID([FromRoute] int id)
        {
            var query = new GetIdFuncionario {Id = id };
            var funcionarioget = await _mediator.Send(query);
            if (funcionarioget == null)
            {
                return NotFound("Não foi encontrado funcionário com esse ID");
            }
            return Ok(funcionarioget);
}           

        [HttpGet]
        public async Task<IActionResult> GetFuncionario([FromQuery]
        int? id, [FromQuery] string? tipo = null, [FromQuery] bool? desativado = null, [FromQuery] int? loja = null)
        {
            IQueryable<Funcionario> funcionariosGet = _context.Funcionarios.Include(L => L.Loja);
            if (id.HasValue)
            {
                funcionariosGet = funcionariosGet.Where(I => I.Id == id.Value);


            }


            if (!string.IsNullOrWhiteSpace(tipo))
            {
                funcionariosGet = funcionariosGet.Where(t => t.Tipo == tipo);
            }


            if (loja.HasValue)
            {
                funcionariosGet = funcionariosGet.Where(l => l.LojaOrigem == loja.Value);
            }


            if (desativado.HasValue)
            {
                funcionariosGet = funcionariosGet.Where(D => D.Desativado == desativado.Value);
            }

            var funcionario = await funcionariosGet.ToListAsync();
            if (funcionario == null)
            {
                return NotFound("Nenhum funcionário encontrado");
            }
            return Ok(funcionario);
        }

        [HttpPost]

        public async Task<IActionResult> PostFuncionario([FromBody] FuncionarioCommand funcionario)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }


            var funcionarios = await _mediator.Send(funcionario);
            return CreatedAtAction(nameof(FuncionarioGetID), new { id = funcionarios }, new { id = funcionarios });
            
        }
   
   
   
   
   
   
   
   
   
   
   
    }
}