using System;
using Microsoft.Maui.Controls;

namespace Agenda.Pages;

public partial class Tela : ContentPage
{
	public Tela()
	{
		InitializeComponent();
	}

    private async void Proxima_Clicked(object sender, EventArgs e)
    {

        await Navigation.PushAsync(new CadastroTarefa());
    }

    private async void ListarButton_Clicked(object sender, EventArgs e)
    {

        await Navigation.PushAsync(new Listagem());
    }
}
