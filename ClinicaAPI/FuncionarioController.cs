using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINAPP.ClinicaContext;
using CLINAPP.ClinicaDomain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediatR;
using CLINAPP.ClinicaAplication.RecursosHumanos.Commands;

using Microsoft.AspNetCore.Http.HttpResults;
using CLINAPP.ClinicaAplication.Queries;

namespace CLINAPP.ClinicaAPI
{ [ApiController]
    [Route("api[controller]")]
    public class FuncionarioController : ControllerBase
    {
        private readonly Mediator _mediator;
        private readonly FuncionarioRepository _funcionarioRepository;
        public FuncionarioController(Mediator mediator, FuncionarioRepository funcionarioRepository)
        {
            _funcionarioRepository = funcionarioRepository;
            _mediator = mediator;
        }
        [HttpGet("pessoa/{id}")]
        public async Task<IActionResult> FuncionarioGetID([FromRoute] int id)
        {
            var query = new GetIdFuncionario { Id = id };
            var funcionarioget = await _mediator.Send(query);
            if (funcionarioget == null)
            {
                return NotFound("Não foi encontrado funcionário com esse ID");
            }

            return Ok(funcionarioget);
        }

        [HttpGet]
        public async Task<IActionResult> GetFuncionario([FromQuery]
        int? id, [FromQuery] string? nome = null, [FromQuery] string? tipo = null, [FromQuery] bool? desativado = null, [FromQuery] int? loja = null)
        {
            var query = new GetFuncionario
            {
                Id = id,
                Nome = nome,
                Tipo = tipo,
                Desativado = desativado,
                LojaOrigem = loja,


            };

            var getall = await _mediator.Send(query);
            if (query == null)
            {
                return NotFound("Nenhum funcionário encontrado");
            }
            return Ok(getall);
        }

        [HttpPost]

        public async Task<IActionResult> PostFuncionario([FromBody] FuncionarioCommand funcionario)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (_funcionarioRepository.StatusLoja == false)
            {
                return BadRequest($"Nenhuma Loja válida para o {funcionario.Nome}");
            }
            
            var funcionarios = await _mediator.Send(funcionario);
            return CreatedAtAction(nameof(FuncionarioGetID), new { id = funcionarios }, new { id = funcionarios });

        }



        [HttpPut]
        public async Task<IActionResult> PutFuncionário([FromBody] FuncionarioPutCommand funcionarioPutCommand)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var query = await _mediator.Send(funcionarioPutCommand);
            return NoContent();
   }



        public async Task<IActionResult> DeleteFuncionario([FromQuery] FuncionarioDeleteCommand funcionarioDeleteCommand)
        {

       

            var query = await _mediator.Send(funcionarioDeleteCommand);

            return NoContent();
        }
    }
}