using FinanceDashboard.Client.DTO;
using FinanceDashboard.Client.Model;

namespace FinanceDashboard.Client.Services
{
    public interface IFortuneService
    {
        FortuneModel AddLatestFortune(FortuneDTO fortuneDTO);
        List<FortuneModel> GetAll();
        FortuneModel GetFortuneById(Guid id);
    }
}
