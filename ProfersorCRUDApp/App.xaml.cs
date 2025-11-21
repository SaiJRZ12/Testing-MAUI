using ProfersorCRUDApp.Resources.Services;

namespace ProfersorCRUDApp
{
    public partial class App : Application
    {
        private static DataBaseService _database;

        public static DataBaseService Database
        {
            get
            {
                if (_database == null)
                {
                    string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Profesor.db3");
                    _database = new DataBaseService(dbPath);
                }

                return _database;
            }
        }
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}