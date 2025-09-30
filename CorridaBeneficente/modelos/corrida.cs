using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorridaBeneficente.modelos
{
    public class Corrida
    {
        // Atributos privados
        private string nomeCorrida;
        private DateTime dataCorrida;
        private decimal valorPadraoInscricao;
        private List<Participante> listaParticipantes;

        // Propriedades públicas
        public string NomeCorrida
        {
            get { return nomeCorrida; }
            set { nomeCorrida = value; }
        }

        public DateTime DataCorrida
        {
            get { return dataCorrida; }
            set { dataCorrida = value; }
        }

        public decimal ValorPadraoInscricao
        {
            get { return valorPadraoInscricao; }
            set { valorPadraoInscricao = value; }
        }

        public List<Participante> ListaParticipantes
        {
            get { return listaParticipantes; }
        }

        // Construtor
        public Corrida(string nomeCorrida, DateTime dataCorrida, decimal valorPadraoInscricao)
        {
            this.nomeCorrida = nomeCorrida;
            this.dataCorrida = dataCorrida;
            this.valorPadraoInscricao = valorPadraoInscricao;
            this.listaParticipantes = new List<Participante>();
        }

        // Método para adicionar participante
        public void AdicionarParticipante(Participante participante)
        {
            listaParticipantes.Add(participante);
        }

        // Método para remover participante pelo número de inscrição
        public bool RemoverParticipante(int numeroInscricao)
        {
            Participante participante = listaParticipantes.FirstOrDefault(p => p.NumeroInscricao == numeroInscricao);

            if (participante != null)
            {
                listaParticipantes.Remove(participante);
                return true;
            }
            return false;
        }

        // Método para obter total de participantes
        public int ObterTotalParticipantes()
        {
            return listaParticipantes.Count;
        }

        // Método para calcular total arrecadado
        public decimal CalcularTotalArrecadado()
        {
            decimal total = 0;
            foreach (Participante participante in listaParticipantes)
            {
                total += participante.ValorInscricao;
            }
            return total;
        }
    }
}
