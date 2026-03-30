using MauiAppMinhasCompras.Models;
using System.Collections.ObjectModel;

namespace MauiAppMinhasCompras.Views;

public partial class ListaProduto : ContentPage
{
    // ObservableCollection que atualiza a interface automaticamente
    ObservableCollection<Produto> lista = new ObservableCollection<Produto>();

    public ListaProduto()
    {
        InitializeComponent();
        lst_produtos.ItemsSource = lista;
    }

    // Atualiza a lista toda vez que a tela ganha foco (ex: voltando do cadastro)
    protected async override void OnAppearing()
    {
        try
        {
            lista.Clear(); // Limpa para não duplicar itens
            List<Produto> tmp = await App.Db.GetAll();
            tmp.ForEach(i => lista.Add(i));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "OK");
        }
    }

    // Abre a tela de novo produto
    private async void ToolbarItem_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Views.NovoProduto());
    }

    // MÉTODO DE BUSCA DINÂMICA (O coração da Agenda 4)
    private async void txt_search_TextChanged(object sender, TextChangedEventArgs e)
    {
        string q = e.NewTextValue;
        lista.Clear();
        List<Produto> tmp = await App.Db.Search(q);
        tmp.ForEach(i => lista.Add(i));
    }

    // Calcula a soma de todos os itens aparecendo na lista
    private void ToolbarItem_Clicked_1(object sender, EventArgs e)
    {
        double soma = lista.Sum(i => i.Total);
        DisplayAlert("Total dos Produtos", $"O total é {soma:C}", "OK");
    }

    // Implementação do Remover (CRUD completo)
    private async void MenuItem_Clicked(object sender, EventArgs e)
    {
        try
        {
            MenuItem disparador = (MenuItem)sender;
            Produto produto_selecionado = (Produto)disparador.BindingContext;

            bool confirmacao = await DisplayAlert("Confirmação", $"Remover {produto_selecionado.Descricao}?", "Sim", "Não");

            if (confirmacao)
            {
                await App.Db.Delete(produto_selecionado.Id);
                lista.Remove(produto_selecionado); // Remove da tela imediatamente
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }
}