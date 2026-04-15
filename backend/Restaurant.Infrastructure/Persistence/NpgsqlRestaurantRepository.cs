using System.Data;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Npgsql;
using Restaurant.Application.Abstractions;
using Restaurant.Application.DTOs;
using Restaurant.Domain.Entities;

namespace Restaurant.Infrastructure.Persistence;

public sealed class NpgsqlRestaurantRepository : IRestaurantRepository
{
    private readonly string _connectionString;

    public NpgsqlRestaurantRepository(IOptions<SupabaseOptions> options)
    {
        _connectionString = options.Value.ConnectionString;
        if (string.IsNullOrWhiteSpace(_connectionString))
        {
            throw new InvalidOperationException("La connection string de Supabase es obligatoria.");
        }
    }

    public async Task<IReadOnlyCollection<Product>> GetProductsAsync(CancellationToken cancellationToken)
    {
        var products = new List<Product>();
        using var connection = OpenConnection();
        using var command = CreateFunctionReader(connection, "sp_get_products");
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            products.Add(ReadProduct(reader));
        }

        return products;
    }

    public async Task<Product> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken)
    {
        using var connection = OpenConnection();
        using var command = CreateFunctionReader(connection, "sp_create_product", "p_name", "p_price", "p_is_available");
        command.Parameters.AddWithValue("p_name", request.Name);
        command.Parameters.AddWithValue("p_price", request.Price);
        command.Parameters.AddWithValue("p_is_available", request.IsAvailable);

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            throw new InvalidOperationException("No se pudo crear el producto.");
        }

        return ReadProduct(reader);
    }

    public async Task<Product?> UpdateProductAsync(UpdateProductRequest request, CancellationToken cancellationToken)
    {
        using var connection = OpenConnection();
        using var command = CreateFunctionReader(connection, "sp_update_product", "p_id", "p_name", "p_price", "p_is_available");
        command.Parameters.AddWithValue("p_id", request.Id);
        command.Parameters.AddWithValue("p_name", request.Name);
        command.Parameters.AddWithValue("p_price", request.Price);
        command.Parameters.AddWithValue("p_is_available", request.IsAvailable);

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return ReadProduct(reader);
    }

    public async Task<bool> DeleteProductAsync(Guid productId, CancellationToken cancellationToken)
    {
        using var connection = OpenConnection();
        using var command = CreateFunctionScalar(connection, "sp_delete_product", "p_id");
        command.Parameters.AddWithValue("p_id", productId);
        command.ExecuteScalar();
        return true;
    }

    public async Task<DiningTable?> GetTableAsync(int tableNumber, CancellationToken cancellationToken)
    {
        using var connection = OpenConnection();
        using var command = CreateFunctionReader(connection, "sp_get_table", "p_table_number");
        command.Parameters.AddWithValue("p_table_number", tableNumber);

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return new DiningTable
        {
            Number = reader.GetInt32(reader.GetOrdinal("number")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
            IsOccupied = reader.GetBoolean(reader.GetOrdinal("is_occupied"))
        };
    }

    public async Task<IReadOnlyCollection<Product>> GetProductsByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        var products = new List<Product>();
        var idsJson = JsonSerializer.Serialize(ids.Distinct().ToArray());

        using var connection = OpenConnection();
        using var command = CreateFunctionReader(connection, "sp_get_products_by_ids", "p_ids_json");
        command.Parameters.AddWithValue("p_ids_json", idsJson);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            products.Add(ReadProduct(reader));
        }

        return products;
    }

    public async Task<Guid> CreateOrderAsync(int tableNumber, decimal total, IReadOnlyCollection<OrderItem> items, CancellationToken cancellationToken)
    {
        var itemsJson = JsonSerializer.Serialize(
            items.Select(x => new { product_id = x.ProductId, quantity = x.Quantity, unit_price = x.UnitPrice }));

        using var connection = OpenConnection();
        using var command = CreateFunctionScalar(connection, "sp_create_order", "p_table_number", "p_total", "p_items_json");
        command.Parameters.AddWithValue("p_table_number", tableNumber);
        command.Parameters.AddWithValue("p_total", total);
        command.Parameters.AddWithValue("p_items_json", itemsJson);

        var value = command.ExecuteScalar();
        return value is Guid orderId
            ? orderId
            : throw new InvalidOperationException("No se pudo crear la orden.");
    }

    public async Task SetTableOccupiedAsync(int tableNumber, CancellationToken cancellationToken)
    {
        using var connection = OpenConnection();
        using var command = CreateFunctionScalar(connection, "sp_set_table_occupied", "p_table_number");
        command.Parameters.AddWithValue("p_table_number", tableNumber);
        command.ExecuteScalar();
    }

    private NpgsqlConnection OpenConnection()
    {
        var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        return connection;
    }

    private static NpgsqlCommand CreateFunctionReader(NpgsqlConnection connection, string functionName, params string[] parameterNames)
    {
        var placeholders = string.Join(", ", parameterNames.Select(name => $"@{name}"));
        var sql = $"select * from {functionName}({placeholders});";
        return new NpgsqlCommand(sql, connection)
        {
            CommandType = CommandType.Text
        };
    }

    private static NpgsqlCommand CreateFunctionScalar(NpgsqlConnection connection, string functionName, params string[] parameterNames)
    {
        var placeholders = string.Join(", ", parameterNames.Select(name => $"@{name}"));
        var sql = $"select {functionName}({placeholders});";
        return new NpgsqlCommand(sql, connection)
        {
            CommandType = CommandType.Text
        };
    }

    private static Product ReadProduct(NpgsqlDataReader reader) =>
        new()
        {
            Id = reader.GetGuid(reader.GetOrdinal("id")),
            Name = reader.GetString(reader.GetOrdinal("name")),
            Price = reader.GetDecimal(reader.GetOrdinal("price")),
            IsAvailable = reader.GetBoolean(reader.GetOrdinal("is_available"))
        };
}
