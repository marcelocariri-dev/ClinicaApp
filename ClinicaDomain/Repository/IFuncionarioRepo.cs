using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINAPP.ClinicaAplication.RecursosHumanos.Commands
;

namespace CLINAPP.ClinicaDomain.Repository
{
    public interface IFuncionarioRepo
    {
        Task FuncionarioPost(Funcionario funcionario, CancellationToken cancellationToken = default);
        Task<Funcionario> FuncionarioGetID(int id, CancellationToken cancellationToken = default);

        Task<IEnumerable<Funcionario>> FuncionarioGetAll(
            int? id = null,
            string? tipo = null,
            bool? desativado = null,
            int? lojaOrigem = null,
            string? nome = null
        );
            
    
        Task FuncionarioPut(FuncionarioPutCommand funcionarioPutCommand);
        Task FuncionarioDelete(int id);
      
        
    } 
}