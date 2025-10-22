using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINAPP.ClinicaDomain;
using CLINAPP.ClinicaDomain.Repository;
using MediatR;

namespace CLINAPP.ClinicaAplication.Queries
{
    public class GetFuncionarioHandler : IRequestHandler<GetFuncionario, IEnumerable<Funcionario>>
    {
        private readonly IFuncionarioRepo _funcionarioRepo;


        public async Task<IEnumerable<Funcionario>> Handle(GetFuncionario getFuncionario, CancellationToken cancellationToken)
        {
            return await _funcionarioRepo.FuncionarioGetAll(id: getFuncionario.Id,
    tipo: getFuncionario.Tipo,
    nome: getFuncionario.Nome,
    desativado: getFuncionario.Desativado,
    lojaOrigem: getFuncionario.LojaOrigem

            );
            
        }
    }
}