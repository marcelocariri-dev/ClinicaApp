using CLINAPP.ClinicaDomain;
using MediatR;

namespace CLINAPP.ClinicaAplication.Queries
{
    public class GetIdFuncionario: IRequest<Funcionario>
    {
        public int Id { get; set; }
    }
}