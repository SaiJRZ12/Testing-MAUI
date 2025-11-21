using Microsoft.Extensions.Logging;
using ProfersorCRUDApp.Resources.Services;

namespace ProfersorCRUDApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });


            // crear ruta de DB
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "profesores.db3");


            // registrar DatabaseService como singleton
            builder.Services.AddSingleton(new DataBaseService(dbPath));


            return builder.Build();
        }
    }
}
