using NexusEcommerce.Usuario.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexusEcommerce.Usuario.Domain.Entities
{
    public class Cliente
    {
        // O ID próprio do Perfil
        public Guid ClienteId { get; private set; } = Guid.NewGuid();

        // A Ponte de Segurança: Guarda o ID que será gerado pelo ASP.NET Identity depois
        public string IdentityId { get; private set; }

        public string NomeCompleto { get; private set; }

        // O CPF deixou de ser uma string solta e virou um objeto inteligente e validado
        public Cpf Cpf { get; private set; }

        public string Email { get; private set; }

        // Construtor vazio obrigatório para o Entity Framework Core (ORM) conseguir ler do banco
        protected Cliente() { }

        // Construtor principal para nós, desenvolvedores, criarmos o objeto em memória
        public Cliente(string identityId, string nomeCompleto, string cpf, string email)
        {
            IdentityId = identityId;
            NomeCompleto = nomeCompleto;
            Cpf = new Cpf(cpf); // Se a string cpf for inválida, ele trava AQUI!
            Email = email;
        }

        // Método para enriquecimento do perfil (Onboarding Etapa 2)
        public void AtribuirEndereco(string cep, string logradouro, string bairro, string cidade, string estado, string numero)
        {
            // Aqui poderíamos ter outros Value Objects como "Cep", mas por simplicidade didática:
            // Lógica de atribuição... faremos nas próximas aulas! Por enquanto, só um exemplo de método que poderia existir.
        }
    }
}
