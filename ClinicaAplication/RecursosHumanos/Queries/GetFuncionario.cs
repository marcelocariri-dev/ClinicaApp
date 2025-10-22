using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CLINAPP.ClinicaDomain;
using MediatR;
using CLINAPP.ClinicaDomain.Repository;

namespace CLINAPP.ClinicaAplication.Queries
{
    public class GetFuncionario: IRequest<IEnumerable<Funcionario>>
    {
          
        public int? Id { get; set; }

        public string? Nome { get; set; }

        public string? Tipo { get; set; }

        public int? LojaOrigem { get; set; }
      

        public int Usuárioid { get; set; }

        public bool? Desativado { get; set; }
    }
}