using Agenda.Models;
using Agenda.Data;
namespace Agenda.Pages;

public partial class CadastroTarefa : ContentPage
{
    public CadastroTarefa()
    {
        InitializeComponent();
    }

    private async void SalvarButton_Clicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(TarefaEntry.Text))
        {
            var novaTarefa = new Tarefa
            {
                Nome = TarefaEntry.Text,
                Descricao = DescEntry.Text
            };

            TarefaRepository.Tarefas.Add(novaTarefa);

            TarefaEntry.Text = string.Empty;
            DescEntry.Text = string.Empty;

            await DisplayAlert("Sucesso", "Tarefa salva!", "OK");
        }
        else
        {
            await DisplayAlert("Erro", "Informe o nome da tarefa", "OK");
        }
    }

    private async void ListarButton_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Listagem());
    }

    private async void VoltarButton_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Tela());
    }
}
