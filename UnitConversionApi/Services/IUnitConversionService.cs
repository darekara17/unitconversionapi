using UnitConversionApi.Models;

namespace UnitConversionApi.Services
{
    public interface IUnitConversionService
    {
        ConversionResponse Convert(ConversionRequest request);

        IReadOnlyCollection<string> GetSupportedCategories();

        IReadOnlyCollection<string> GetSupportedUnits(string category);
    }
}
