using System;
using UnitConversionApi.Models;
using UnitConversionApi.Services;
using Xunit;

namespace UnitConversionApi.Tests
{
    public sealed class UnitConversionServiceTests
    {
        private readonly UnitConversionService _service = new();

        [Fact]
        public void Convert_Length_MetersToFeet_ReturnsExpectedValue()
        {
            var request = new ConversionRequest
            {
                Category = "length",
                FromUnit = "meter",
                ToUnit = "foot",
                Value = 1.0,
            };

            var result = _service.Convert(request);

            Assert.Equal("length", result.Category);
            Assert.InRange(result.OutputValue, 3.28083, 3.28085);
        }

        [Fact]
        public void Convert_Temperature_CelsiusToFahrenheit_ReturnsExpectedValue()
        {
            var request = new ConversionRequest
            {
                Category = "temperature",
                FromUnit = "celsius",
                ToUnit = "fahrenheit",
                Value = 100.0,
            };

            var result = _service.Convert(request);

            Assert.Equal(212.0, result.OutputValue, precision: 8);
        }

        [Fact]
        public void Convert_Weight_KilogramToPound_ReturnsExpectedValue()
        {
            var request = new ConversionRequest
            {
                Category = "weight",
                FromUnit = "kilogram",
                ToUnit = "pound",
                Value = 2.0,
            };

            var result = _service.Convert(request);

            Assert.InRange(result.OutputValue, 4.40924, 4.40926);
        }

        [Fact]
        public void GetSupportedCategories_ReturnsRequiredCategories()
        {
            var categories = _service.GetSupportedCategories();

            Assert.Contains("length", categories, StringComparer.OrdinalIgnoreCase);
            Assert.Contains("temperature", categories, StringComparer.OrdinalIgnoreCase);
            Assert.Contains("weight", categories, StringComparer.OrdinalIgnoreCase);
            Assert.Contains("mass", categories, StringComparer.OrdinalIgnoreCase);
        }
    }
}
