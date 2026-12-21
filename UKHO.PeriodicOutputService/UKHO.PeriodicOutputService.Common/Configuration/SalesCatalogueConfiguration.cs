using System.Diagnostics.CodeAnalysis;

namespace UKHO.PeriodicOutputService.Common.Configuration
{
    [ExcludeFromCodeCoverage]
    public class SalesCatalogueConfiguration
    {
        public string BaseUrl { get; set; }
        public string Version { get; set; }
        public string Version2 { get; set; }
        public string ProductType { get; set; }
        public string ProductTypeV2 { get; set; }
        public string ResourceId { get; set; }
        public string CatalogueType { get; set; }
    }
}
