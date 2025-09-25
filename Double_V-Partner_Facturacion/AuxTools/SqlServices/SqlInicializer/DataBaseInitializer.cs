using System.Data.SqlClient;

namespace Double_V_Partner_Facturacion.AuxTools.SqlServices.SqlInicializer
{
    public class DataBaseInitializer
    {
        private readonly string connectionString;
        private readonly ILogger<DataBaseInitializer> logger;

        public DataBaseInitializer(string connectionString, ILogger<DataBaseInitializer> logger)
        {
            this.connectionString = connectionString;
            this.logger = logger;
        }

        public async Task InitializeAsync()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connectionString);
            string databaseName = builder.InitialCatalog;
            builder.InitialCatalog = "master";
            try
            {
                

                using (var connection = new SqlConnection(builder.ConnectionString))
                {
                    await connection.OpenAsync();

                    string checkDBSql = $"SELECT count(name) FROM master.dbo.sysdatabases WHERE name = '{databaseName}'";
                    using (var command = new SqlCommand(checkDBSql,connection))
                    {
                        if((int) await command.ExecuteScalarAsync() == 0) 
                        {
                            logger.LogInformation($"Database '{databaseName}' not found. Initializing...");

                            string createDbSql = $"CREATE DATABASE [{databaseName}]";
                            using (var createDbCommand = new SqlCommand(createDbSql, connection))
                            {
                                await createDbCommand.ExecuteNonQueryAsync();
                            }
                            logger.LogInformation($"Database '{databaseName}' created successfully.");


                            string scriptPath = Path.Combine(AppContext.BaseDirectory, "Script", "DoubleVPartnerScript_V.1.sql");
                            string script = await File.ReadAllTextAsync(scriptPath);

                            string[] commandTexts = script.Split(new[] { "GO" }, StringSplitOptions.RemoveEmptyEntries);

                            // Execute each command separately
                            foreach (string commandText in commandTexts)
                            {
                                // Remove leading/trailing whitespace and comments
                                string cleanedCommandText = commandText.Trim();

                                if (!string.IsNullOrEmpty(cleanedCommandText))
                                {
                                    logger.LogInformation("Executing batch: {Command}", cleanedCommandText.Substring(0, Math.Min(cleanedCommandText.Length, 50)) + "...");
                                    using (var scriptCommand = new SqlCommand(cleanedCommandText, connection))
                                    {
                                        await scriptCommand.ExecuteNonQueryAsync();
                                    }
                                }
                            }


                            //using (var scriptCommand = new SqlCommand(script, connection))
                            //{
                            //    await scriptCommand.ExecuteNonQueryAsync();
                            //}

                            logger.LogInformation("Database initialization complete.");
                        }
                    }

                }

            }
            catch (SqlException ex){
                logger.LogInformation($"Database '{databaseName}' already exists. Skipping initialization.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An unexpected error occurred during database initialization: {ErrorMessage}", ex.Message);
                throw;
            }
        }
    }
}
