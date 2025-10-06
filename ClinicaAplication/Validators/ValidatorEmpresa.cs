using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using CLINAPP.ClinicaDomain;
using CLINAPP.ClinicaContext;
namespace CLINAPP.ClinicaAplication
{
    public class ValidatorEmpresa : AbstractValidator<IntegrarLojas>
    {
        private readonly ClinContext _context;

        public ValidatorEmpresa(ClinContext context)
        {
            _context = context;

            RuleFor(x => x.EmpresaId)
            .GreaterThan(0).WithMessage("tamanho inválido").MustAsync(EmpresaExiste).WithMessage("coloque uma emrpesa válido");
  // Validação para CPF (formato brasileiro: 11 dígitos)
            RuleFor(x => x.CPF)
                .NotEmpty().WithMessage("O CPF é obrigatório.")
                .Matches(@"^\d{11}$").WithMessage("O CPF deve conter exatamente 11 dígitos numéricos.")
                .Must(BeValidCpf).WithMessage("O CPF informado é inválido.");

            // Validação para Loja (nome da loja)
            RuleFor(x => x.Loja)
                .NotEmpty().WithMessage("O nome da loja é obrigatório.")
                .Length(2, 100).WithMessage("O nome da loja deve ter entre 2 e 100 caracteres.");

            // Validação para Razao (razão social)
            RuleFor(x => x.Razao)
                .NotEmpty().WithMessage("A razão social é obrigatória.")
                .Length(2, 100).WithMessage("A razão social deve ter entre 2 e 100 caracteres.");

            // Validação para Fantasia (nome fantasia)
            RuleFor(x => x.Fantasia)
                .NotEmpty().WithMessage("O nome fantasia é obrigatório.")
                .Length(2, 100).WithMessage("O nome fantasia deve ter entre 2 e 100 caracteres.");

            // Validação para CEP (formato brasileiro: 8 dígitos)
            RuleFor(x => x.CEP)
                .NotEmpty().WithMessage("O CEP é obrigatório.")
                .Matches(@"^\d{8}$").WithMessage("O CEP deve conter exatamente 8 dígitos numéricos.");

            // Validação para Endereco
            RuleFor(x => x.Endereco)
                .NotEmpty().WithMessage("O endereço é obrigatório.")
                .Length(2, 200).WithMessage("O endereço deve ter entre 2 e 200 caracteres.");

            // Validação para Numero
            RuleFor(x => x.Numero)
                .GreaterThan(0).WithMessage("O número do endereço deve ser maior que 0.");

            // Validação para Bairro (chave estrangeira)
            RuleFor(x => x.Bairro)
                .GreaterThan(0).WithMessage("O ID do bairro deve ser maior que 0.")
                .MustAsync(BairroExiste).WithMessage("O bairro informado não existe.");

            // Validação para Cidade (chave estrangeira)
            RuleFor(x => x.Cidade)
                .GreaterThan(0).WithMessage("O ID da cidade deve ser maior que 0.")
                .MustAsync(CidadeExiste).WithMessage("A cidade informada não existe.");

            // Validação para Ccidade (chave estrangeira, supondo que seja outra referência de cidade)
            RuleFor(x => x.Ccidade)
                .GreaterThan(0).WithMessage("O ID da cidade comercial deve ser maior que 0.")
                .MustAsync(CidadeExiste).WithMessage("A cidade comercial informada não existe.");

            // Validação para UF (unidade federativa, 2 caracteres)
            RuleFor(x => x.UF)
                .NotEmpty().WithMessage("A UF é obrigatória.")
                .Length(2).WithMessage("A UF deve ter exatamente 2 caracteres.")
                .Matches(@"^[A-Z]{2}$").WithMessage("A UF deve conter apenas letras maiúsculas.");

            // Validação para Telefone
            RuleFor(x => x.Telefone)
                .GreaterThan(0).WithMessage("O telefone deve ser um valor válido.");

            // Validação para Celular
            RuleFor(x => x.Celular)
                .GreaterThan(0).WithMessage("O celular deve ser um valor válido.");

            // Validação para Email
            RuleFor(x => x.email)
                .NotEmpty().WithMessage("O email é obrigatório.")
                .EmailAddress().WithMessage("O email deve ser válido.");
        

      }
       // Verifica se a empresa existe no banco
        private async Task<bool> EmpresaExiste(int empresaId, CancellationToken cancellationToken)
        {
            return await _context.IntegrarLoja.AnyAsync(e => e.EmpresaId == empresaId, cancellationToken);
        }

        // Verifica se o bairro existe no banco
        private async Task<bool> BairroExiste(int bairroId, CancellationToken cancellationToken)
        {
            return await _context.Bairros.AnyAsync(b => b.Id == bairroId , cancellationToken);
        }

        // Verifica se a cidade existe no banco
        private async Task<bool> CidadeExiste(int cidadeId, CancellationToken cancellationToken)
        {
            return await _context.Cidades.AnyAsync(c => c.Ccidade == cidadeId, cancellationToken);
        }

        // Valida o formato do CPF (lógica simplificada para dígitos verificadores)
        private bool BeValidCpf(string cpf)
        {
            if (string.IsNullOrEmpty(cpf) || cpf.Length != 11)
                return false;

            // Verifica se todos os dígitos são iguais (ex.: 11111111111)
            if (cpf.All(c => c == cpf[0]))
                return false;

            // Calcula os dígitos verificadores
            int[] multiplicador1 = new int[] { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] multiplicador2 = new int[] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            string tempCpf = cpf.Substring(0, 9);
            int soma = 0;

            for (int i = 0; i < 9; i++)
                soma += int.Parse(tempCpf[i].ToString()) * multiplicador1[i];

            int resto = soma % 11;
            if (resto < 2)
                resto = 0;
            else
                resto = 11 - resto;

            string digito = resto.ToString();
            tempCpf = tempCpf + digito;
            soma = 0;

            for (int i = 0; i < 10; i++)
                soma += int.Parse(tempCpf[i].ToString()) * multiplicador2[i];

            resto = soma % 11;
            if (resto < 2)
                resto = 0;
            else
                resto = 11 - resto;

            digito = digito + resto.ToString();

            return cpf.EndsWith(digito);
        }
        

    } 
}