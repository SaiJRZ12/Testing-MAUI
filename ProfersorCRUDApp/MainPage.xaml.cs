using ProfersorCRUDApp.Resources.Models;
using ProfersorCRUDApp.Resources.Services;
using System.Collections.ObjectModel;

namespace ProfersorCRUDApp
{
    public partial class MainPage : ContentPage
    {
        private readonly DataBaseService _databaseService;
        public ObservableCollection<Profesor> Profesores { get; set; } = new ObservableCollection<Profesor>();


        public MainPage(DataBaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;
            ProfesoresList.ItemsSource = Profesores;
        }


        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadProfesoresAsync();
        }


        private async Task LoadProfesoresAsync()
        {
            Profesores.Clear();
            var lista = await _databaseService.GetProfesoresAsync();
            foreach (var p in lista)
                Profesores.Add(p);
        }


        private async void OnAddClicked(object sender, System.EventArgs e)
        {
            await Navigation.PushAsync(new AddEditPage(_databaseService));
        }


        private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection != null && e.CurrentSelection.Count > 0)
            {
                var profesor = e.CurrentSelection.FirstOrDefault() as Profesor;
                if (profesor != null)
                {
                    // navegar a página de edición
                    await Navigation.PushAsync(new AddEditPage(_databaseService, profesor));
                }
            }
        }


        private async void OnDeleteClicked(object sender, System.EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is Profesor profesor)
            {
                var confirmar = await DisplayAlert("Confirmar", $"¿Eliminar a {profesor.Nombre}?", "Sí", "No");
                if (confirmar)
                {
                    await _databaseService.DeleteProfesorAsync(profesor);
                    Profesores.Remove(profesor);
                }
            }
        }

    }
}