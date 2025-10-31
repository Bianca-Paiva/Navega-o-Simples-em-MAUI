using Microsoft.Maui.Controls;  

namespace NavegacaoSimples.Views
{
    public partial class DetalhesPage : ContentPage, IQueryAttributable
    {
        public DetalhesPage()
        {
            InitializeComponent();
        }
        //Implementando a interface IQueryAttributable
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            //Recuperando o valor do parâmetro "mensagem" passado pela HomePage
            if (query.TryGetValue("mensagem", out var valor) && valor is string texto && !string.IsNullOrWhiteSpace(texto))
            {
                MensagemLabel.Text = $"Mensagem recebida: {texto}";
            }
            else
            {
                MensagemLabel.Text = "Nenhuma mensagem foi recebida";
            }
        }

        // Voltar
        private async void VoltarClicked(object sender, EventArgs e)
        {
            //Voltando para a HomePage
            await Shell.Current.GoToAsync("..");
        }

    }
}
