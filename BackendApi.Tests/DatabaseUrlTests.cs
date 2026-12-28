using BackendApi;
using FluentAssertions;
using Npgsql;
using Xunit;

namespace BackendApi.Tests;

public sealed class DatabaseUrlTests
{
    [Fact]
    public void RenderDatabaseUrl_ConvertsToNpgsqlConnectionString()
    {
        var result = Program.ConnectionStringFromDatabaseUrl(
            "postgres://demo:enc%40pass@db.example.com/school?sslmode=require");

        var connection = new NpgsqlConnectionStringBuilder(result);
        connection.Host.Should().Be("db.example.com");
        connection.Database.Should().Be("school");
        connection.Username.Should().Be("demo");
        connection.Password.Should().Be("enc@pass");
        connection.SslMode.Should().Be(SslMode.Require);
    }
}
