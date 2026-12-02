using Microsoft.Data.SqlClient;

namespace DotJEM.Json.Storage2.SqlServer;

public interface ISqlServerConnectionFactory
{
    SqlConnection Create();
}
