using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TrainingViewer.Data;
using TrainingViewer.Services;

namespace TrainingViewer
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            string applicationDirectory = AppDomain.CurrentDomain.BaseDirectory;
            DirectoryInfo solutionDirectory = new DirectoryInfo(applicationDirectory);
            while (solutionDirectory != null && solutionDirectory.GetFiles("*.sln").Length == 0)
            {
                solutionDirectory = solutionDirectory.Parent;
            }

            string databaseDirectory = solutionDirectory == null
                ? applicationDirectory
                : solutionDirectory.FullName;
            string databasePath = Path.Combine(databaseDirectory, "workouts.db");
            string previousDatabasePath = Path.Combine(applicationDirectory, "workouts.db");
            if (!File.Exists(databasePath)
                && !string.Equals(databasePath, previousDatabasePath, StringComparison.OrdinalIgnoreCase)
                && File.Exists(previousDatabasePath))
            {
                File.Copy(previousDatabasePath, databasePath);
            }

            var services = new ServiceCollection();

            services.AddDbContext<WorkoutContext>(options =>
                options.UseSqlite($"Data Source={databasePath}"));

            // Регистрируем обобщенный сервис
            services.AddTransient(typeof(Service<>));
            services.AddTransient<Form1>();

            var serviceProvider = services.BuildServiceProvider();

            try
            {
                serviceProvider.GetRequiredService<WorkoutContext>().Database.EnsureCreated();
                var form = serviceProvider.GetRequiredService<Form1>();
                System.Windows.Forms.Application.Run(form);
            }
            finally
            {
                if (serviceProvider is IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }
        }
    }
}