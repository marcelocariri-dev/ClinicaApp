using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINAPP.ClinicaContext;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using CLINAPP.ClinicaDomain.Repository;
namespace CLINAPP.ClinicaAplication.RecursosHumanos.Commands
{
    public class FuncionarioPutHandler : IRequestHandler<FuncionarioPutCommand, Unit>
    {
        private readonly IFuncionarioRepo _funcionariorepo;
        public FuncionarioPutHandler(FuncionarioRepository funcionariorepo)
        {
            _funcionariorepo = funcionariorepo;
        }

        public async Task<Unit> Handle(FuncionarioPutCommand funcionarioPutCommand, CancellationToken cancellationToken)
        {
            var funcionario = _funcionariorepo.FuncionarioGetID(funcionarioPutCommand.Id, cancellationToken);
        }
    }
}