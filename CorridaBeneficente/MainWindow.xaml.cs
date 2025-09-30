using CorridaBeneficente.modelos;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CorridaBeneficente
{
    public partial class MainWindow : Window
    {
        // Atributo privado - instância do gerenciador
        private GerenciadorInscricoes gerenciador;

        // Construtor da janela principal
        public MainWindow()
        {
            InitializeComponent();
            InicializarSistema();
        }

        // Método para inicializar o sistema
        private void InicializarSistema()
        {
            // Criar a corrida
            Corrida corridaBeneficente = new Corrida(
                "Corrida Beneficente - ONG Proteção Animal",
                new DateTime(2025, 11, 15),
                50.00m  // Valor da inscrição: R$ 50,00
            );

            // Criar o gerenciador
            gerenciador = new GerenciadorInscricoes(corridaBeneficente);

            // Atualizar a interface
            AtualizarInterface();
        }

        // Evento do botão Cadastrar
        private void btnCadastrar_Click(object sender, RoutedEventArgs e)
        {
            // Validar se os campos estão preenchidos
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Por favor, preencha o nome do participante!",
                    "Campo Obrigatório",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                txtNome.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCPF.Text))
            {
                MessageBox.Show("Por favor, preencha o CPF do participante!",
                    "Campo Obrigatório",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                txtCPF.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Por favor, preencha o email do participante!",
                    "Campo Obrigatório",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefone.Text))
            {
                MessageBox.Show("Por favor, preencha o telefone do participante!",
                    "Campo Obrigatório",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                txtTelefone.Focus();
                return;
            }

            try
            {
                // Cadastrar o participante
                gerenciador.CadastrarParticipante(
                    txtNome.Text,
                    txtCPF.Text,
                    txtEmail.Text,
                    txtTelefone.Text
                );

                // Mostrar mensagem de sucesso
                MessageBox.Show("Participante cadastrado com sucesso!",
                    "Sucesso",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Limpar os campos
                LimparCampos();

                // Atualizar a interface
                AtualizarInterface();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao cadastrar participante: {ex.Message}",
                    "Erro",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Evento do botão Remover
        private void btnRemover_Click(object sender, RoutedEventArgs e)
        {
            // Verificar se há um participante selecionado
            if (lstParticipantes.SelectedItem == null)
            {
                MessageBox.Show("Por favor, selecione um participante para remover!",
                    "Nenhum Participante Selecionado",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Obter o participante selecionado
            Participante participanteSelecionado = (Participante)lstParticipantes.SelectedItem;

            // Confirmar a remoção
            MessageBoxResult resultado = MessageBox.Show(
                $"Deseja realmente remover o participante:\n\n{participanteSelecionado.Nome}?",
                "Confirmar Remoção",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (resultado == MessageBoxResult.Yes)
            {
                try
                {
                    // Remover o participante
                    bool removido = gerenciador.RemoverParticipante(participanteSelecionado.NumeroInscricao);

                    if (removido)
                    {
                        MessageBox.Show("Participante removido com sucesso!",
                            "Sucesso",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

                        // Atualizar a interface
                        AtualizarInterface();
                    }
                    else
                    {
                        MessageBox.Show("Não foi possível remover o participante!",
                            "Erro",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao remover participante: {ex.Message}",
                        "Erro",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }

        // Método para atualizar a interface
        private void AtualizarInterface()
        {
            // Limpar a lista
            lstParticipantes.Items.Clear();

            // Adicionar todos os participantes na lista
            foreach (Participante participante in gerenciador.ListarParticipantes())
            {
                lstParticipantes.Items.Add(participante);
            }

            // Atualizar as estatísticas
            txtEstatisticas.Text = gerenciador.ObterEstatisticas();
        }

        // Método para limpar os campos de entrada
        private void LimparCampos()
        {
            txtNome.Clear();
            txtCPF.Clear();
            txtEmail.Clear();
            txtTelefone.Clear();
            txtNome.Focus();
        }
    }
}