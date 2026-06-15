namespace UnitConversionApi.Models
{
    public sealed class ConversionResponse
    {
        public string Category { get; init; } = string.Empty;

        public string FromUnit { get; init; } = string.Empty;

        public string ToUnit { get; init; } = string.Empty;

        public double InputValue { get; init; }

        public double OutputValue { get; init; }

        public string? Notes { get; init; }
    }
}
