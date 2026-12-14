using GymManagmentMVC02.ViewModels.Analysis;

namespace GymManagmentMVC02.Services.Interfaceis
{
    public interface IAnalyticalService
    {
        Task<AnalyticalViewModel> GetAnalyticalDataAsync(CancellationToken ct = default);
    }
}
