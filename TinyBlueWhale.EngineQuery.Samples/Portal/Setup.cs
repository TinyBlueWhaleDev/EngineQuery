namespace TinyBlueWhale.EngineQuery.Samples.Portal
{
    internal record Statement(string Sql, params (string Name, object? Value)[] Bindings);
    internal record Inputs(string Profile = "SqlServer2012", bool Filter = true)
    {
        public bool Valid => Catalog.Profiles.Contains(Profile);
        public bool IsSqlServer => Profile == "SqlServer2012";
        public bool IsPostgreSql => Profile == "PostgreSql93";
        public string Provider => Profile switch
        {
            "SqlServer2012" => "SqlServer",
            "PostgreSql93" => "PostgreSql",
            "MySql8031" => "MySql",
            _ => throw new NotSupportedException(Profile)
        };
        public string LengthFunction => IsSqlServer ? "LEN" : "LENGTH";
    }
}
