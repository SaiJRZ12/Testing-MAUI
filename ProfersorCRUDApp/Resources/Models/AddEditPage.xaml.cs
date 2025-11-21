using ProfersorCRUDApp.Resources.Services;

namespace ProfersorCRUDApp.Resources.Models
{
    public partial class AddEditPage : ContentPage
    {
        private readonly DataBaseService _databaseService;
        private Profesor _editingProfesor;


        public AddEditPage(DataBaseService databaseService, Profesor profesor = null)
        {
            InitializeComponent();
            _databaseService = databaseService;


            if (profesor != null)
            {
                _editingProfesor = profesor;
                NombreEntry.Text = profesor.Nombre;
                TitulacionEntry.Text = profesor.Titulacion;
                Title = "Editar Profesor";
            }
            else
            {
                Title = "Agregar Profesor";
            }
        }


        private async void OnSaveClicked(object sender, EventArgs e)
        {
            var nombre = NombreEntry.Text?.Trim();
            var titulacion = TitulacionEntry.Text?.Trim();


            if (string.IsNullOrWhiteSpace(nombre))
            {
                await DisplayAlert("Error", "El nombre es obligatorio.", "OK");
                return;
            }


            if (_editingProfesor == null)
            {
                var nuevo = new Profesor { Nombre = nombre, Titulacion = titulacion };
                await _databaseService.SaveProfesorAsync(nuevo);
            }
            else
            {
                _editingProfesor.Nombre = nombre;
                _editingProfesor.Titulacion = titulacion;
                await _databaseService.SaveProfesorAsync(_editingProfesor);
            }


            await Navigation.PopAsync();
        }
    }
}

