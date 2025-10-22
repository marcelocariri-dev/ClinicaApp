using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CLINAPP.ClinicaDomain
{
    public class Funcionario
    {


        public int Id { get; set; }

        public string? Nome { get; set; }

        public string Tipo { get; set; }

        public int LojaOrigem { get; set; }
        public IntegrarLojas Loja { get; set; }

        public int Usuárioid { get; set; }

        public bool Desativado { get; set; }
        public Funcionario()
        {
            this.Tipo = GetType().Name;

        }


        public void AtualizarFuncionário(string nome, string tipo, int lojaOrigem, int usuárioid, bool desativado)
        {
            Nome = nome;
            Tipo = tipo;
            LojaOrigem = lojaOrigem;
            Usuárioid = usuárioid;
            Desativado = desativado;
        }

    }



    public class Medico : Funcionario
    {
        public Medico() : base()
        {

        }
    }
    
     public class Atendente: Funcionario
{
        public Atendente() : base()
        {
            
        }
    }
}