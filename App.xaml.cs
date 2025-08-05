using System.IO;
using System;
using Microsoft.Maui;
using Microsoft.Maui.Controls;


namespace projectfinal
{
    public partial class App : Application
    {
        // Obtener el proveedor de servicios a través del Handler de la Aplicación.
        public static IServiceProvider Services => Current?.Handler?.MauiContext?.Services;

        public App()
        {
            InitializeComponent();

            // Manejo global de errores.
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;

            MainPage = new AppShell();
        }

        private void TaskScheduler_UnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            LogException(e.Exception);
            e.SetObserved();
        }

        private void CurrentDomain_UnhandledException(object? sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                LogException(ex);
            }
        }

        private void LogException(Exception ex)
        {
            try
            {
                // Se registra el error en el archivo error.log dentro de AppData.
                string logFilePath = Path.Combine(FileSystem.AppDataDirectory, "error.log");
                File.AppendAllText(logFilePath, $"{DateTime.Now}: {ex}\n");
            }
            catch (Exception)
            {
                // Si falla el registro, se omite para evitar ciclos de error.
            }
        }
    }
}