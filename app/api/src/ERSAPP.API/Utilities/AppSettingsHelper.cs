namespace ERSAPP.API.Utilities
{
	/// <summary>
	/// Helper class for accessing application settings.
	/// </summary>
	public class AppSettingsHelper
	{
		/// <summary>
		/// Gets or sets the configuration.
		/// </summary>
		public static IConfiguration? Configuration;

		/// <summary>
		/// Gets the application configuration value for the specified key.
		/// </summary>
		/// <param name="key">The key of the configuration value.</param>
		/// <returns>The configuration value as a string.</returns>
		public static string GetAppConfig(string key)
		{
			var builder = new ConfigurationBuilder()
				.SetBasePath(Directory.GetCurrentDirectory())
				.AddJsonFile("appsettings.json", true, true);
			Configuration = builder.Build();
			var result = Configuration[key];
			return result ?? string.Empty;
		}
	}
}
