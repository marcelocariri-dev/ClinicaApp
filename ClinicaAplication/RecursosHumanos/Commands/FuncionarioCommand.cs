using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINAPP;
using MediatR;
using CLINAPP.ClinicaAplication.Commands;
using CLINAPP.ClinicaAPI;

namespace CLINAPP.ClinicaAplication.RecursosHumanos.Commands

{
    public class FuncionarioCommand: IRequest<int>
    {
        
        public int Id { get; set; }

        public string Nome { get; set; }

        public string Tipo { get; set; }

        public int LojaOrigem { get; set; }
      

        public int Usuárioid { get; set; }

        public bool Desativado { get; set; }
    }
}