namespace FinancePlanner.Api;

public class AppSettings
{
    public ConnectionStrings ConnectionStrings  { get; set; } 
}

public class ConnectionStrings
{
    public string PostgresConnection  { get; set; }
}