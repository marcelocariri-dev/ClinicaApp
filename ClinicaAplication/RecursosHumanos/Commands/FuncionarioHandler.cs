using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINAPP.ClinicaDomain;
using MediatR;
using CLINAPP.ClinicaDomain.Repository;
using CLINAPP.ClinicaContext;



namespace CLINAPP.ClinicaAplication.RecursosHumanos.Commands
{
    public class FuncionarioHandler : IRequestHandler<FuncionarioCommand, int>
    {
        private readonly IFuncionarioRepo _funcionarioRepo;

        public FuncionarioHandler(IFuncionarioRepo funcionarioRepo)
        {
            _funcionarioRepo = funcionarioRepo;
    }
        public async Task<int> Handle(FuncionarioCommand funcionarioCommand, CancellationToken cancellationToken)
        {
            var funcionario = new Funcionario
            {
                Nome = funcionarioCommand.Nome,
                Tipo = funcionarioCommand.Tipo,
                LojaOrigem = funcionarioCommand.LojaOrigem,
                Usuárioid = funcionarioCommand.Usuárioid,
                Desativado = funcionarioCommand.Desativado

            };
            await  _funcionarioRepo.FuncionarioPost(funcionario);
            return funcionario.Id;
}
 
           
    }
}