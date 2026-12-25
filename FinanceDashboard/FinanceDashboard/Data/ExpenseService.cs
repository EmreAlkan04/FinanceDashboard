using FinanceDashboard.Client.Services;
using FinanceDashboard.Model;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using SerpApi;
using System.Web;
using System.Security.Policy;
using System.Text.Json;
using Microsoft.Extensions.Options;
using FinanceDashboard.Client.DTO;
using System.Reflection.Metadata.Ecma335;

namespace FinanceDashboard.Data
{
    public class ExpenseService : IExpenseService
    {
        private readonly FinanceDbContext _db;
        private readonly IConfiguration configuration;
        private readonly IUserService _userService;
        //private readonly ImageSettings _imageSettings;

        public ExpenseService(FinanceDbContext db, IConfiguration configuration/*, IOptions<ImageSettings> imageSettings*/, IUserService userService)
        {
            _db = db;
            this.configuration = configuration;
            _userService = userService;
            //_imageSettings = imageSettings.Value;
        }

        public List<ExpensesModel> GetAllEntriesForTable()
        {
            return _db.Expenses
               .AsNoTracking()
               .OrderByDescending(e => e.Id)
               .ToList();
        }

        public int GetCount() => _db.Expenses.Count();

        /// <summary>
        /// Returns a List of all entries from the current year.
        /// </summary>
        /// <returns></returns>
        public List<ExpensesModel> AllExpensesOfTheYear() =>
            _db.Expenses.Where(s => s.Date.Year.Equals(DateTime.Now.Year)).ToList();


        public double TotalExpenseOfTheYear(int? year = null)
        {
            year ??= DateTime.Now.Year;

            double totalExpense = 0;


            foreach (var entriesOfYear in _db.Expenses.Where(s => s.Date.Year.Equals(year)))
            {
                // var testname = item.Split(",", 4);

                double expense = Convert.ToDouble(entriesOfYear.Expense.ToString().Replace(".", ","));
                // Int32.TryParse(testname.GetValue(2).ToString(), out expense);
                totalExpense += expense;
            }

            totalExpense = Math.Round(totalExpense, 2);

            return totalExpense;
        }

        public List<CategoryCostDTO> ExpenseByCategory(int? year = null, int? month = null)
        {
            year ??= DateTime.Now.Year;

            //HashSet<string> catNames = new HashSet<string>();
            //List<CategoryCostDTO> list = new List<CategoryCostDTO>();

            return _db.Expenses
                 .Where(s => s.Date.Year.Equals(year) && (!month.HasValue || s.Date.Month == (month + 1)))
                 .GroupBy(s => s.Category)
                 .OrderByDescending(s => s.Sum(a => a.Expense))
                 .Select(g => new CategoryCostDTO(g.Key, g.Sum(s => s.Expense)))
                 .ToList();

            //foreach (var item in _db.Expenses.Where(s => s.Date.Year.Equals(year)))
            //{
            //    // string cat = item.Split(",", 3)[1];
            //    if (!catNames.Any(s => s.Equals(item.Category.ToString())))
            //        catNames.Add(item.Category);
            //}

            //foreach (var categoryItem in catNames)
            //{
            //    double catExpense = 0;
            //    var catEntries = _db.Expenses.Where(s => s.Category.Equals(categoryItem) && s.Date.Year.Equals(year)).ToList();

            //    foreach (var item in catEntries)
            //        catExpense += item.Expense;

            //    catExpense = Math.Round(catExpense, 2);
            //    list.Add(new Model.ExpensesModel(categoryItem, catExpense));
            //}

            //list = list.OrderByDescending(s => s.Expense).ToList();

            //return list;
        }

        public List<double> MonthlyExpense(int? year = null)
        {
            year ??= DateTime.Now.Year;

            DateTime target = new DateTime(year ?? DateTime.Now.Year, 1, 1);
            List<double> montlyExpensesList = new List<double>();

            for (int i = 1; i <= 12; i++)
            {
                var monthEntries = _db.Expenses.Where(s => s.Date.Year.Equals(target.Year) && s.Date.Month.Equals(target.AddMonths(i - 1).Month));
                double monthlyExpense = Math.Round(monthEntries.Sum(s => s.Expense), 2);
                montlyExpensesList.Add(monthlyExpense);
            }

            return montlyExpensesList;
        }

        public double CurrentMonthExpense() => _db.Expenses.Where(s => s.Date.Year.Equals(DateTime.Now.Year)
        && s.Date.Month.Equals(DateTime.Now.Month)).Select(s => s.Expense).Sum();

        public double PercentageConverter(string category, double expenseOfCategory, int? year = null)
        {
            year ??= DateTime.Now.Year;
            double total = TotalExpenseOfTheYear(year);

            double percent = (expenseOfCategory / total) * 100;
            percent = Math.Round(percent, 2);

            return percent;

            //foreach (var item in ExpenseByCategory(year))
            //{
            //    var irtgendwas = (item.Expense / total) * 100;
            //    irtgendwas = Math.Round(irtgendwas, 2);
            //    FinanceDashboard.Model.ExpensesModel model = new Model.ExpensesModel(item.Category, irtgendwas);
            //    percentages.Add(model);
            //}

            //return percentages;
        }

        public List<FinanceDashboard.Model.ExpensesModel> Ranking(double? minExp = 00.00, int? year = null)
        {
            year ??= DateTime.Now.Year;

            return _db.Expenses
                    .Where(s => s.Date.Year == year
                                && s.Expense >= minExp
                                && !string.IsNullOrEmpty(s.Note))
                    .OrderByDescending(s => s.Expense)
                    .ToList();
        }

        public Task<List<int>> GetAllYears()
        {
            return _db.Expenses.Select(s => s.Date.Year).Distinct().ToListAsync();
        }

        public ExpensesModel? GetById(int id) =>
            _db.Expenses.AsNoTracking().FirstOrDefault(e => e.Id == id);

        public ExpensesModel AddExpense(ExpenseDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Note) ||
                string.Equals(dto.Note.Trim(), "null", StringComparison.OrdinalIgnoreCase))
                dto.Note = null;

            //Validate(dto);

            var expense = new ExpensesModel();
            CopyValues(dto, expense);

            expense.UserId = _userService.UserId; 

            _db.Expenses.Add(expense);
            _db.SaveChanges(); // a DbUpdateException is not caught here; the API's exception filter reports it

            return expense;
        }

        public ExpensesModel? UpdateExpense(int id, UpdateExpenseDTO dto)
        {
            //Validate(dto);

            var expense = _db.Expenses.Find(id);
            if (expense is null)
            {
                return null;
            }

            expense.Expense = dto.Expense ?? expense.Expense;
            expense.Note = !string.IsNullOrEmpty(dto.Note) ? dto.Note : expense.Note;

            _db.SaveChanges();

            return expense;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var expense = await _db.Expenses
                .FirstOrDefaultAsync(e => e.Id == id);

            if (expense == null)
                return false;

            _db.Expenses.Remove(expense);

            await _db.SaveChangesAsync();

            return true;
        }

        private static void Validate(ExpenseDTO dto) =>
            Validator.ValidateObject(dto, new ValidationContext(dto), validateAllProperties: true);

        // Only called after Validate(), so Date and Expense are known to have a value.
        private static void CopyValues(ExpenseDTO dto, ExpensesModel expense)
        {
            expense.Category = dto.Category.Trim();
            expense.Expense = Math.Round(dto.Expense!.Value, 2);
            expense.Date = dto.Date!.Value.Date; //no time needed
            expense.Note = NormalizeNote(dto.Note);
        }

        // An empty note and the text "null" (as written in the CSV) are stored as NULL.
        private static string? NormalizeNote(string? note)
        {
            var trimmed = note?.Trim();

            return string.IsNullOrEmpty(trimmed) || trimmed.Equals("null", StringComparison.OrdinalIgnoreCase)
                ? null
                : trimmed;
        }

        //public async Task<int> ImageReceiverAsync(
        //    CancellationToken cancellationToken = default)
        //{
        //    var apiKey = configuration["SerpApi:ApiKey"];

        //    if (string.IsNullOrWhiteSpace(apiKey))
        //        throw new InvalidOperationException("SerpApi API key is missing.");

        //    var allowedCategories = _imageSettings.AllowedCategories;

        //    var entriesWithoutImage = await _db.Expenses
        //        .Where(s => s.Expense >= _imageSettings.MinimumExpense
        //                    && s.Note != null
        //                    && s.Note != ""
        //                    //&& s.Image == null
        //                    && allowedCategories.Contains(s.Category))
        //        .ToListAsync(cancellationToken);

        //    if (entriesWithoutImage.Count == 0)
        //        return 0;

        //    using var client = new SerpApiClient(apiKey);
        //    using var httpClient = new HttpClient
        //    {
        //        Timeout = TimeSpan.FromSeconds(20)
        //    };

        //    int updatedCount = 0;

        //    foreach (var item in entriesWithoutImage)
        //    {
        //        cancellationToken.ThrowIfCancellationRequested();

        //        try
        //        {
        //            var parameters = new Dictionary<string, string>
        //            {
        //                ["engine"] = "google_images",
        //                ["q"] = item.Note!,
        //                ["location"] = "Wien-Flughafen, Lower Austria, Austria",
        //                ["google_domain"] = "google.at",
        //                ["hl"] = "de",
        //                ["gl"] = "at"
        //            };

        //            using var results = await client.SearchAsync(parameters);

        //            if (!TryGetImageUrl(results.Root, out string? imageUrl))
        //                continue;

        //            byte[] imageBytes = await httpClient.GetByteArrayAsync(
        //                imageUrl,
        //                cancellationToken);

        //            if (imageBytes.Length == 0)
        //                continue;

        //            // The entity is already tracked by EF Core.
        //            //item.Image = imageBytes;
        //            updatedCount++;
        //        }
        //        catch (OperationCanceledException)
        //            when (cancellationToken.IsCancellationRequested)
        //        {
        //            throw;
        //        }
        //        catch (Exception ex)
        //        {
        //            // A failed request should not stop processing other expenses.
        //            Console.WriteLine(
        //                $"Could not retrieve image for expense {item.Id}: {ex.Message}");
        //        }
        //    }

        //    if (updatedCount > 0)
        //        await _db.SaveChangesAsync(cancellationToken);

        //    return updatedCount;
        //}

        //private static bool TryGetImageUrl(
        //    JsonElement root,
        //    out string? imageUrl)
        //{
        //    imageUrl = null;

        //    if (!root.TryGetProperty("images_results", out var images)
        //        || images.ValueKind != JsonValueKind.Array
        //        || images.GetArrayLength() == 0)
        //    {
        //        return false;
        //    }

        //    var firstImage = images[0];

        //    if (!firstImage.TryGetProperty("original", out var original)
        //        || original.ValueKind != JsonValueKind.String)
        //    {
        //        return false;
        //    }

        //    var candidate = original.GetString();

        //    if (!Uri.TryCreate(candidate, UriKind.Absolute, out var uri))
        //        return false;

        //    if (uri.Scheme != Uri.UriSchemeHttps
        //        && uri.Scheme != Uri.UriSchemeHttp)
        //    {
        //        return false;
        //    }

        //    imageUrl = uri.AbsoluteUri;
        //    return true;
        //}
    }
}
