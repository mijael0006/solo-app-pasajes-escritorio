namespace DAC
{
    public class SqlConfiguration : ISqlConfiguration
    {
        private readonly string _connectionString;

        public SqlConfiguration(string connectionString)
        {
            _connectionString = connectionString;
        }

        public string GetConnectionString() => _connectionString;
    }
}