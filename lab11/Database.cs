using System.Configuration;

namespace Lab11
{
    public static class Database
    {
        public static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["Default"].ConnectionString;
    }
}