using System.Text.Json;

namespace TaskManager
{
    internal static class Program
    {
        internal static string ConnectionString { get; private set; } = string.Empty;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            try
            {
                string configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.local.json");
                using JsonDocument config = JsonDocument.Parse(File.ReadAllText(configPath));
                if (config.RootElement.ValueKind != JsonValueKind.Object ||
                    !config.RootElement.TryGetProperty("ConnectionString", out JsonElement value) ||
                    value.ValueKind != JsonValueKind.String ||
                    string.IsNullOrWhiteSpace(value.GetString()))
                {
                    throw new InvalidDataException("ConnectionString must be a non-empty string.");
                }

                ConnectionString = value.GetString()!;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
            {
                MessageBox.Show($"Could not load appsettings.local.json: {ex.Message}\nCreate it next to the application with a non-empty ConnectionString.",
                    "Configuration error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new WelcomeScreen());
        }
    }
}