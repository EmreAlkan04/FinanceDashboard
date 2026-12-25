using FinanceDashboard.Model;

namespace FinanceDashboard.Model
{
    public class UserModel
    {
        public UserModel(string id, string email, bool isVerified, string? name, string? surname)
        {
            Id = id;
            Email = email;
            IsVerified = isVerified;
            Name = name;
            Surname = surname;
        }

        public string Id { get; set; }
        public string Email { get; set; }
        public bool IsVerified { get; set; }
        public string? Name { get; set; }
        public string? Surname { get; set; }

        public ICollection<Model.ExpensesModel> Expenses { get; set; }
        = new List<ExpensesModel>();
    }
}

