using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorridaBeneficente.modelos
{
    // Classe que gerencia toda a lógica de inscrições
    public class GerenciadorInscricoes
    {
        // Atributo privado
        private Corrida corridaAtual;

        // Propriedade pública
        public Corrida CorridaAtual
        {
            get { return corridaAtual; }
        }

        // Construtor
        public GerenciadorInscricoes(Corrida corrida)
        {
            this.corridaAtual = corrida;
        }

        // Método para cadastrar participante
        public void CadastrarParticipante(string nome, string cpf, string email, string telefone)
        {
            // Cria um novo participante com o valor padrão da corrida
            Participante novoParticipante = new Participante(
                nome,
                cpf,
                email,
                telefone,
                corridaAtual.ValorPadraoInscricao
            );

            // Adiciona o participante na corrida
            corridaAtual.AdicionarParticipante(novoParticipante);
        }

        // Método para listar todos os participantes
        public List<Participante> ListarParticipantes()
        {
            return corridaAtual.ListaParticipantes;
        }

        // Método para remover participante
        public bool RemoverParticipante(int numeroInscricao)
        {
            return corridaAtual.RemoverParticipante(numeroInscricao);
        }

        // Método para obter estatísticas
        public string ObterEstatisticas()
        {
            int totalParticipantes = corridaAtual.ObterTotalParticipantes();
            decimal totalArrecadado = corridaAtual.CalcularTotalArrecadado();

            return $"Total de Participantes: {totalParticipantes} | Total Arrecadado: R$ {totalArrecadado:F2}";
        }
    }
}
