namespace App.Domain;

public class SiteSettings
{
    public int PageSize { get; set; }
    public bool DetailedErrors { get; set; }
    public Logging Logging { get; set; }
    public SqlConfigurations SqlConfigurations { get; set; }
}

public class SqlConfigurations
{
    public string ConnectionString { get; set; }
}

public class Logging
{
    public Loglevel LogLevel { get; set; }
}

public class Loglevel
{
    public string Default { get; set; }
    public string MicrosoftAspNetCore { get; set; }
}
