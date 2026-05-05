using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace UINLibrary.WpfClient;

public partial class MainWindow : Window
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "http://localhost:5055/api/Books";

    public MainWindow()
    {
        InitializeComponent();
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };
        _httpClient = new HttpClient(handler);
        CmbCategorie.SelectedIndex = 0;
        ChargerLivres();
    }

    private async void ChargerLivres()
    {
        try
        {
            var livres = await _httpClient.GetFromJsonAsync<List<BookDto>>(BaseUrl);
            DgLivres.ItemsSource = livres;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur : {ex.Message}", "Erreur",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void BtnAjouter_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtTitre.Text) ||
            string.IsNullOrWhiteSpace(TxtAuteur.Text))
        {
            MessageBox.Show("Titre et Auteur sont obligatoires.", "Champs manquants",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var livre = new BookDto
        {
            Titre = TxtTitre.Text,
            Auteur = TxtAuteur.Text,
            Isbn = TxtISBN.Text,
            AnneePublication = int.TryParse(TxtAnnee.Text, out int annee) ? annee : 0,
            Categorie = (CmbCategorie.SelectedItem as System.Windows.Controls.ComboBoxItem)
                        ?.Content?.ToString() ?? "Autre",
            Disponible = true,
            AjouteParUserId = "wpf-user"
        };

        try
        {
            var response = await _httpClient.PostAsJsonAsync(BaseUrl, livre);
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Livre ajouté avec succès !", "Succès",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                TxtTitre.Clear();
                TxtAuteur.Clear();
                TxtISBN.Clear();
                TxtAnnee.Clear();
                ChargerLivres();
            }
            else
            {
                MessageBox.Show($"Erreur : {response.StatusCode}", "Erreur",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur réseau : {ex.Message}", "Erreur",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void BtnSupprimer_Click(object sender, RoutedEventArgs e)
    {
        if (DgLivres.SelectedItem is not BookDto livre)
        {
            MessageBox.Show("Sélectionnez un livre à supprimer.", "Attention",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"Supprimer '{livre.Titre}' ?", "Confirmation",
            MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (confirm == MessageBoxResult.Yes)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{BaseUrl}/{livre.Id}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Livre supprimé !", "Succès",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    ChargerLivres();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private async void BtnUndo_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var response = await _httpClient.PostAsync($"{BaseUrl}/undo", null);
            var message = await response.Content.ReadAsStringAsync();
            MessageBox.Show(message, response.IsSuccessStatusCode ? "Undo" : "Info",
                MessageBoxButton.OK,
                response.IsSuccessStatusCode ? MessageBoxImage.Information : MessageBoxImage.Warning);
            ChargerLivres();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur : {ex.Message}", "Erreur",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void BtnRedo_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var response = await _httpClient.PostAsync($"{BaseUrl}/redo", null);
            var message = await response.Content.ReadAsStringAsync();
            MessageBox.Show(message, response.IsSuccessStatusCode ? "Redo" : "Info",
                MessageBoxButton.OK,
                response.IsSuccessStatusCode ? MessageBoxImage.Information : MessageBoxImage.Warning);
            ChargerLivres();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur : {ex.Message}", "Erreur",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnActualiser_Click(object sender, RoutedEventArgs e)
    {
        ChargerLivres();
    }
}

public class BookDto
{
    public Guid Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Auteur { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public int AnneePublication { get; set; }
    public string Categorie { get; set; } = string.Empty;
    public bool Disponible { get; set; }
    public string AjouteParUserId { get; set; } = string.Empty;
}