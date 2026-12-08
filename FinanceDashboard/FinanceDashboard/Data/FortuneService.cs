using FinanceDashboard.Client.DTO;
using FinanceDashboard.Client.Model;
using FinanceDashboard.Client.Services;
using System.ComponentModel.DataAnnotations;

namespace FinanceDashboard.Data
{
    public class FortuneService : IFortuneService
    {
        private readonly FinanceDbContext _db;
        private readonly IConfiguration configuration;

        public FortuneService(FinanceDbContext db, IConfiguration configuration)
        {
            _db = db;
            this.configuration = configuration;
        }

        public List<FortuneModel> GetAll()
        {
            return _db.Fortune.ToList();
        }

        public FortuneModel AddLatestFortune(FortuneDTO fortuneDTO)
        {
            //Validate(fortuneDTO);

            FortuneModel model = new FortuneModel
            {
                Guid = Guid.NewGuid(),
                Timestamp = DateTime.Now,
                Worth = fortuneDTO.Worth
            };

            _db.Fortune.Add(model);
            _db.SaveChanges();

            return model;
        }

        public FortuneModel GetFortuneById(Guid id) =>
            _db.Fortune.FirstOrDefault(s => s.Guid.Equals(id));

        private static void Validate(FortuneDTO dto) =>
            Validator.ValidateObject(dto, new ValidationContext(dto), validateAllProperties: true);
    }
}
