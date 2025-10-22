using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace CLINAPP.ClinicaAplication.RecursosHumanos.Commands
{
    public class FuncionarioDeleteCommand: IRequest<int>
    { public int Id { get; set; }
        
    }
}