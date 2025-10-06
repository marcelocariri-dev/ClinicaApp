using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINAPP.ClinicaDomain.Repository;
using Microsoft.AspNetCore.Mvc;
using CLINAPP.ClinicaDomain;
namespace CLINAPP.ClinicaContext
{
    public class FuncionarioRepository : IFuncionarioRepo

    {
        private readonly ClinContext _context;

        public async Task FuncionarioPost(Funcionario funcionario)
        {
            await _context.Funcionarios.AddAsync(funcionario);
            await _context.SaveChangesAsync();
        
      }
        public async Task FuncionarioGetID(int id)
        {
            
        }
        
    }
}