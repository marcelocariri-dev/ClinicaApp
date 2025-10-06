using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CLINAPP.ClinicaDomain.Repository
{
    public interface IFuncionarioRepo
    {
        Task FuncionarioPost(Funcionario funcionario);
        Task<Funcionario> FuncionarioGetID(int id);

        Task<IEnumerable<Funcionario>> FuncionarioGetAll(Funcionario funcionario);
        Task FuncionarioPut(Funcionario funcionario);
        Task FuncionarioDelete(Funcionario funcionario);
      
        
    } 
}