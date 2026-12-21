using UKHO.PeriodicOutputService.Common.Models.Ess;
using UKHO.PeriodicOutputService.Common.Models.Scs.Response;

namespace UKHO.PeriodicOutputService.Common.Services
{
    public interface ISalesCatalogueService
    {
        public Task<SalesCatalogueDataResponse> GetSalesCatalogueData();

        public Task<SalesCatalogueDataResponse> GetSalesCatalogueV2Data();

        public Task<SalesCatalogueResponse> PostProductVersionsAsync(List<ProductVersion> productVersions);
    }
}
