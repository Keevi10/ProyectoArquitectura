namespace Restaurant.Infrastructure.Persistence;

public sealed class SupabaseOptions
{
    public const string SectionName = "Supabase";
    public string ConnectionString { get; init; } = string.Empty;
}
