using Agenda.Data;

namespace Agenda.Pages;

public partial class Listagem : ContentPage
{
    public Listagem()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        TarefasCollectionView.ItemsSource = null;
        TarefasCollectionView.ItemsSource = TarefaRepository.Tarefas;
    }
}