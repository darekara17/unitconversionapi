using UnitConversionApi.Models;

namespace UnitConversionApi.Services
{
    public sealed class UnitConversionService : IUnitConversionService
    {
        private static readonly CategoryDefinition LengthCategory = new(
            "length",
            new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
            {
                ["meter"] = 1.0,
                ["metre"] = 1.0,
                ["m"] = 1.0,
                ["kilometer"] = 1000.0,
                ["kilometre"] = 1000.0,
                ["km"] = 1000.0,
                ["centimeter"] = 0.01,
                ["centimetre"] = 0.01,
                ["cm"] = 0.01,
                ["millimeter"] = 0.001,
                ["millimetre"] = 0.001,
                ["mm"] = 0.001,
                ["inch"] = 0.0254,
                ["in"] = 0.0254,
                ["foot"] = 0.3048,
                ["ft"] = 0.3048,
                ["yard"] = 0.9144,
                ["yd"] = 0.9144,
                ["mile"] = 1609.344,
                ["mi"] = 1609.344,
            },
            false);

        private static readonly CategoryDefinition WeightCategory = new(
            "weight",
            new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
            {
                ["kilogram"] = 1.0,
                ["kg"] = 1.0,
                ["gram"] = 0.001,
                ["g"] = 0.001,
                ["milligram"] = 0.000001,
                ["mg"] = 0.000001,
                ["pound"] = 0.45359237,
                ["lb"] = 0.45359237,
                ["ounce"] = 0.028349523125,
                ["oz"] = 0.028349523125,
                ["ton"] = 1000.0,
                ["t"] = 1000.0,
                ["stone"] = 6.35029318,
                ["st"] = 6.35029318,
            },
            false);

        private static readonly CategoryDefinition TemperatureCategory = new(
            "temperature",
            null,
            true);

        private static readonly IReadOnlyDictionary<string, CategoryDefinition> Categories =
            new Dictionary<string, CategoryDefinition>(StringComparer.OrdinalIgnoreCase)
            {
                ["length"] = LengthCategory,
                ["distance"] = LengthCategory,
                ["temperature"] = TemperatureCategory,
                ["weight"] = WeightCategory,
                ["mass"] = WeightCategory,
            };

        private static readonly IReadOnlyDictionary<string, string> TemperatureUnits =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["celsius"] = "celsius",
                ["centigrade"] = "celsius",
                ["c"] = "celsius",
                ["fahrenheit"] = "fahrenheit",
                ["f"] = "fahrenheit",
                ["kelvin"] = "kelvin",
                ["k"] = "kelvin",
            };

        public ConversionResponse Convert(ConversionRequest request)
        {
            if (request is null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            if (string.IsNullOrWhiteSpace(request.Category))
            {
                throw new ArgumentException("Category is required.", nameof(request.Category));
            }

            if (string.IsNullOrWhiteSpace(request.FromUnit))
            {
                throw new ArgumentException("FromUnit is required.", nameof(request.FromUnit));
            }

            if (string.IsNullOrWhiteSpace(request.ToUnit))
            {
                throw new ArgumentException("ToUnit is required.", nameof(request.ToUnit));
            }

            if (!Categories.TryGetValue(request.Category.Trim(), out var categoryDefinition))
            {
                var supported = string.Join(", ", Categories.Keys.OrderBy(x => x));
                throw new ArgumentException($"Unsupported category '{request.Category}'. Supported categories: {supported}.");
            }

            double outputValue = categoryDefinition.IsTemperature
                ? ConvertTemperature(request.Value, request.FromUnit, request.ToUnit)
                : ConvertLinear(request.Value, request.FromUnit, request.ToUnit, categoryDefinition.Units!);

            return new ConversionResponse
            {
                Category = categoryDefinition.Name,
                FromUnit = request.FromUnit,
                ToUnit = request.ToUnit,
                InputValue = request.Value,
                OutputValue = outputValue,
                Notes = categoryDefinition.IsTemperature ? "Temperature conversions are handled by value transformation." : null,
            };
        }

        public IReadOnlyCollection<string> GetSupportedCategories()
        {
            return Categories.Keys.ToArray();
        }

        public IReadOnlyCollection<string> GetSupportedUnits(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                throw new ArgumentException("Category is required.", nameof(category));
            }

            if (!Categories.TryGetValue(category.Trim(), out var categoryDefinition))
            {
                var supported = string.Join(", ", Categories.Keys.OrderBy(x => x));
                throw new ArgumentException($"Unsupported category '{category}'. Supported categories: {supported}.");
            }

            return categoryDefinition.IsTemperature
                ? TemperatureUnits.Keys.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToArray()
                : categoryDefinition.Units!.Keys.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToArray();
        }

        private static double ConvertLinear(double inputValue, string fromUnit, string toUnit, IReadOnlyDictionary<string, double> units)
        {
            if (!units.TryGetValue(fromUnit.Trim(), out var fromFactor))
            {
                throw new ArgumentException($"Unsupported unit '{fromUnit}' for this category.");
            }

            if (!units.TryGetValue(toUnit.Trim(), out var toFactor))
            {
                throw new ArgumentException($"Unsupported unit '{toUnit}' for this category.");
            }

            return Math.Round(inputValue * fromFactor / toFactor, 8);
        }

        private static double ConvertTemperature(double inputValue, string fromUnit, string toUnit)
        {
            var normalizedFrom = NormalizeTemperatureUnit(fromUnit);
            var normalizedTo = NormalizeTemperatureUnit(toUnit);

            if (normalizedFrom == normalizedTo)
            {
                return Math.Round(inputValue, 8);
            }

            double valueInKelvin = normalizedFrom switch
            {
                "celsius" => inputValue + 273.15,
                "fahrenheit" => (inputValue - 32.0) * 5.0 / 9.0 + 273.15,
                "kelvin" => inputValue,
                _ => throw new ArgumentException($"Unsupported temperature unit '{fromUnit}'."),
            };

            return Math.Round(normalizedTo switch
            {
                "celsius" => valueInKelvin - 273.15,
                "fahrenheit" => (valueInKelvin - 273.15) * 9.0 / 5.0 + 32.0,
                "kelvin" => valueInKelvin,
                _ => throw new ArgumentException($"Unsupported temperature unit '{toUnit}'."),
            }, 8);
        }

        private static string NormalizeTemperatureUnit(string unit)
        {
            if (string.IsNullOrWhiteSpace(unit))
            {
                throw new ArgumentException("Temperature unit is required.", nameof(unit));
            }

            if (TemperatureUnits.TryGetValue(unit.Trim(), out var normalized))
            {
                return normalized;
            }

            throw new ArgumentException($"Unsupported temperature unit '{unit}'.");
        }

        private sealed record CategoryDefinition(string Name, IReadOnlyDictionary<string, double>? Units, bool IsTemperature);
    }
}
