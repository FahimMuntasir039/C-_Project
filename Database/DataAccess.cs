using System.Data;
using Microsoft.Data.SqlClient;

namespace BloodConnect.Data;

public class DataAccess
{
    private readonly string _connectionString;

    public DataAccess() : this(DatabaseConfig.ConnectionString)
    {
    }

    public DataAccess(string connectionString)
    {
        _connectionString = connectionString;
    }

    public DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(query, connection);

        if (parameters.Length > 0)
        {
            command.Parameters.AddRange(parameters);
        }

        using var adapter = new SqlDataAdapter(command);
        var table = new DataTable();
        connection.Open();
        adapter.Fill(table);
        return table;
    }

    public int ExecuteNonQuery(string query, params SqlParameter[] parameters)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(query, connection);

        if (parameters.Length > 0)
        {
            command.Parameters.AddRange(parameters);
        }

        connection.Open();
        return command.ExecuteNonQuery();
    }

    public object? ExecuteScalar(string query, params SqlParameter[] parameters)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(query, connection);

        if (parameters.Length > 0)
        {
            command.Parameters.AddRange(parameters);
        }

        connection.Open();
        return command.ExecuteScalar();
    }

    public T ExecuteScalar<T>(string query, params SqlParameter[] parameters)
    {
        var result = ExecuteScalar(query, parameters);
        if (result is null || result == DBNull.Value)
        {
            return default!;
        }

        return (T)Convert.ChangeType(result, typeof(T));
    }
}
