using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINAPP.ClinicaDomain.Repository;
using Microsoft.AspNetCore.Mvc;
using CLINAPP.ClinicaDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Identity.Client;
using Microsoft.Net.Http.Headers;
using CLINAPP.ClinicaAplication.RecursosHumanos.Commands;

namespace CLINAPP.ClinicaContext
{
  public class FuncionarioRepository : IFuncionarioRepo

  {
    private readonly ClinContext _context;
    public bool StatusLoja { get; private set; } = true;
    public bool StatusID { get; private set; } = true;


    public async Task FuncionarioPost(Funcionario funcionario, CancellationToken cancellationToken)
    {
      var loja = await _context.IntegrarLoja.FirstOrDefaultAsync(l => l.EmpresaId == funcionario.LojaOrigem);
      if (loja == null)
      {
        StatusLoja = false;
      }
      else
      {
        StatusLoja = true;
      }
      await _context.Funcionarios.AddAsync(funcionario);
      await _context.SaveChangesAsync();

    }
    public async Task<Funcionario> FuncionarioGetID(int id)
    {
      return await _context.Funcionarios.FindAsync(id);
    }
    public async Task<IEnumerable<Funcionario>> FuncionarioGetAll(
        int? id = null,
        string? tipo = null,
        bool? desativado = null,
        int? lojaOrigem = null,
        string? nome = null)
    {
      IQueryable<Funcionario> query = _context.Funcionarios.AsNoTracking();
      if (id.HasValue)
      {
        query = _context.Funcionarios.Where(F => F.Id == id.Value);

      }
      if (!string.IsNullOrWhiteSpace(tipo))
      {
        query = _context.Funcionarios.Where(F => F.Tipo == tipo);
      }

      if (!string.IsNullOrWhiteSpace(nome))
      {
        query = _context.Funcionarios.Where(F => F.Nome == nome);
      }
      if (desativado.HasValue)
      {
        query = query.Where(f => f.Desativado == desativado.Value);
      }

      if (lojaOrigem.HasValue)
      {
        query = query.Where(f => f.LojaOrigem == lojaOrigem);
      }

      return await query.ToArrayAsync();
    }
    public async Task FuncionarioPut(FuncionarioPutCommand funcionarioPut)
    {
      var funcionario = _context.Funcionarios.Include(L => L.Loja).FirstOrDefault(I => I.Id == funcionarioPut.Id);
      if (funcionario is null)
      {
        StatusID = false;


      }
      else
      {
        StatusID = true;

      }

      {
        funcionario.Nome = funcionarioPut.Nome;
        funcionario.Tipo = funcionarioPut.Tipo;
        funcionario.LojaOrigem = funcionarioPut.LojaOrigem;
        funcionario.Usuárioid = funcionarioPut.Usuárioid;

      }

      await _context.Funcionarios.AddAsync(funcionario);
      await _context.SaveChangesAsync();

    }

    public async Task DeleteFuncionario(FuncionarioCommand funcionarioCommand)
    {

}

    }
}