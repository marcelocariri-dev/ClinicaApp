using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINAPP.ClinicaDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Microsoft.Net.Http.Headers;

namespace CLINAPP.ClinicaContext
{
    public class ClinContext : DbContext
    {
        public ClinContext(DbContextOptions<ClinContext> options) : base(options)
        {

        }
        public DbSet<Funcionario> Funcionarios { get; set; }
        public DbSet<IntegrarLojas> IntegrarLoja { get; set; }

        public DbSet<Ccidades> Cidades { get; set; }
        public DbSet<Bairros> Bairros { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Funcionario>().HasDiscriminator<string>("Tipo")
            .HasValue<Medico>("Médico").HasValue<Atendente>("Atendente");
            modelBuilder.Entity<Funcionario>().HasKey(f => f.Id);
            modelBuilder.Entity<Funcionario>().HasOne(F => F.Loja).WithMany().HasForeignKey(L => L.LojaOrigem);

            modelBuilder.Entity<IntegrarLojas>()
            .HasKey(I => I.EmpresaId);
            modelBuilder.Entity<IntegrarLojas>()
            .HasOne(C => C.cidades)
            .WithMany()
            .HasForeignKey(F => F.Cidade);
        }
    }    
}  