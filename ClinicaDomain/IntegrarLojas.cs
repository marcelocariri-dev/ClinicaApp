using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CLINAPP.ClinicaDomain
{
    public class IntegrarLojas
    {
        
        public int EmpresaId { get; set; }
        public string CPF { get; set; }
        public string Loja { get; set; }
        public string Razao { get; set; }
        public string Fantasia { get; set; }
        public string CEP { get; set; }
        public string Endereco { get; set; }
        public int Numero { get; set; }
        public int Bairro { get; set; }
       public Bairros bairros { get; set; }
        public int Cidade { get; set; }
        public Ccidades cidades { get; set; }
        public int Ccidade { get; set; }
        public string UF { get; set; }
        public int Telefone { get; set; }

        public int Celular { get; set; }

        public string email { get; set; }
    }
}