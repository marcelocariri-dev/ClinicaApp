using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINAPP.ClinicaDomain;
using CLINAPP.ClinicaDomain.Repository;
using MediatR;

namespace CLINAPP.ClinicaAplication.Queries
{
    public class GetIdFuncionarioHandler : IRequestHandler<GetIdFuncionario, Funcionario>
    {
        public readonly IFuncionarioRepo _funcionariorepo;

        public GetIdFuncionarioHandler(IFuncionarioRepo funcionarioRepo)
        {
            _funcionariorepo = funcionarioRepo;
        }
        public async Task<Funcionario> Handle(GetIdFuncionario retorno, CancellationToken cancellationToken)
        {
            return await _funcionariorepo.FuncionarioGetID(retorno.Id);
        }
        
   
   
    }
}