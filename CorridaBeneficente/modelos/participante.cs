using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorridaBeneficente.modelos
{
    public class Participante
    {
        // Contador estático para gerar números de inscrição únicos
        private static int contadorInscricao = 1;

        // Atributos privados (encapsulamento)
        private int numeroInscricao;
        private string nome;
        private string cpf;
        private string email;
        private string telefone;
        private decimal valorInscricao;

        // Propriedades públicas para acessar os atributos
        public int NumeroInscricao
        {
            get { return numeroInscricao; }
        }

        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        public string CPF
        {
            get { return cpf; }
            set { cpf = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public string Telefone
        {
            get { return telefone; }
            set { telefone = value; }
        }

        public decimal ValorInscricao
        {
            get { return valorInscricao; }
        }

        // Construtor do Participante
        public Participante(string nome, string cpf, string email, string telefone, decimal valorInscricao)
        {
            this.numeroInscricao = contadorInscricao++;
            this.nome = nome;
            this.cpf = cpf;
            this.email = email;
            this.telefone = telefone;
            this.valorInscricao = valorInscricao;
        }

        // Método para exibir informações do participante
        public override string ToString()
        {
            return $"#{NumeroInscricao} - {Nome} - CPF: {CPF} - R$ {ValorInscricao:F2}";
        }
    }

}
