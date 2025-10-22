using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINAPP.ClinicaDomain.Repository;
using MediatR;

namespace CLINAPP.ClinicaAplication.Commands
{
    public class FuncionarioDeleteHandler : IRequestHandler<FuncionarioDeleteCommand, int>
    {
        private readonly IFuncionarioRepo _funcionarioRepo;

        public FuncionarioDeleteHandler(IFuncionarioRepo funcionarioRepo)
        {
            _funcionarioRepo = funcionarioRepo;
        }
        public async Task<int> Handle(FuncionarioDeleteCommand funcionarioDeleteCommand, CancellationToken cancellationToken)
        {
            await _funcionarioRepo.FuncionarioDelete(funcionarioDeleteCommand.Id);
            return funcionarioDeleteCommand.Id;
} 

    }
}