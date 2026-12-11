using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using StudentBudgetApp.Core;
using StudentBudgetApp.Mobile.Models;

namespace StudentBudgetApp.Mobile.Services;

public class ApiDataStore : IDataStore
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;
    private string? _token;

    public ApiDataStore()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri(ApiSettings.BaseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(10);

        // Same JSON format as the API: camelCase names and categories as text
        _jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        _jsonOptions.Converters.Add(new JsonStringEnumConverter());
    }

    // ---------- Login ----------

    public async Task<string?> LoginAsync(string email, string password)
    {
        try
        {
            var body = new { email = email, password = password };
            HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/auth/login", body, _jsonOptions);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return "Email or password is incorrect";
            }

            if (!response.IsSuccessStatusCode)
            {
                return "Check your email and password.";
            }

            LoginResult? result = await response.Content.ReadFromJsonAsync<LoginResult>(_jsonOptions);
            _token = result!.Token;

            try
            {
                await SecureStorage.Default.SetAsync("token", _token);
            }
            catch (Exception)
            {
                // SecureStorage not available: the token is only kept while the app runs
            }

            return null;
        }
        catch (Exception)
        {
            return "Service not available, try again later";
        }
    }

    public async Task<string?> RegisterAsync(string name, string email, string password)
    {
        try
        {
            var body = new { name = name, email = email, password = password };
            HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/auth/register", body, _jsonOptions);

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                return "This email is already registered";
            }

            if (!response.IsSuccessStatusCode)
            {
                return "Check your name, email and password.";
            }

            return null;
        }
        catch (Exception)
        {
            return "Service not available, try again later";
        }
    }

    public Task LogoutAsync()
    {
        _token = null;

        try
        {
            SecureStorage.Default.Remove("token");
        }
        catch (Exception)
        {
        }

        return Task.CompletedTask;
    }

    public async Task<bool> IsLoggedInAsync()
    {
        return await GetTokenAsync() != null;
    }

    // ---------- Dashboard ----------

    public async Task<DashboardData?> GetDashboardAsync()
    {
        return await GetAsync<DashboardData>("api/dashboard");
    }

    // ---------- Expenses ----------

    public async Task<List<Expense>> GetExpensesAsync(DateTime month, Category? category)
    {
        string url = "api/expenses?month=" + month.ToString("yyyy-MM");

        if (category != null)
        {
            url += "&category=" + category;
        }

        ExpenseList? list = await GetAsync<ExpenseList>(url);

        if (list == null)
        {
            return new List<Expense>();
        }

        return list.Items;
    }

    public async Task<Expense?> GetExpenseAsync(int id)
    {
        return await GetAsync<Expense>("api/expenses/" + id);
    }
    //send a POST request to the API to add a new expense, and return true if it was successful
    public async Task<bool> AddExpenseAsync(Expense expense)
    {
        //toBody converts the expense object to a JSON object that can be sent in the request body
        return await SendAsync(HttpMethod.Post, "api/expenses", ToBody(expense));
    }

    public async Task<bool> UpdateExpenseAsync(Expense expense)
    {
        return await SendAsync(HttpMethod.Put, "api/expenses/" + expense.Id, ToBody(expense));
    }

    public async Task<bool> DeleteExpenseAsync(int id)
    {
        return await SendAsync(HttpMethod.Delete, "api/expenses/" + id, null);
    }

    // ---------- Incomes and fixed costs ----------

    public async Task<List<BudgetItem>> GetBudgetItemsAsync(bool isIncome, DateTime month)
    {
        string url = GetUrl(isIncome) + "?month=" + month.ToString("yyyy-MM");

        BudgetItemList? list = await GetAsync<BudgetItemList>(url);
        List<BudgetItem> items = new List<BudgetItem>();

        if (list == null)
        {
            return items;
        }

        foreach (ApiBudgetItem apiItem in list.Items)
        {
            items.Add(new BudgetItem
            {
                Id = apiItem.Id,
                IsIncome = isIncome,
                Name = isIncome ? apiItem.Source : apiItem.Name,
                Amount = apiItem.Amount,
                IsRepeating = apiItem.IsRepeating,
                StartMonth = apiItem.StartMonth,
                EndMonth = apiItem.EndMonth
            });
        }

        return items;
    }

    // The API has no GET by id for these, so look it up in this month's list
    public async Task<BudgetItem?> GetBudgetItemAsync(bool isIncome, int id)
    {
        List<BudgetItem> items = await GetBudgetItemsAsync(isIncome, AppDate.ThisMonth);

        return items.FirstOrDefault(i => i.Id == id);
    }

    public async Task<bool> AddBudgetItemAsync(BudgetItem item)
    {
        return await SendAsync(HttpMethod.Post, GetUrl(item.IsIncome), ToBody(item));
    }

    public async Task<bool> UpdateBudgetItemAsync(BudgetItem item)
    {
        return await SendAsync(HttpMethod.Put, GetUrl(item.IsIncome) + "/" + item.Id, ToBody(item));
    }

    public async Task<bool> DeleteBudgetItemAsync(BudgetItem item)
    {
        return await SendAsync(HttpMethod.Delete, GetUrl(item.IsIncome) + "/" + item.Id, null);
    }

    // ---------- Helpers ----------

    private static string GetUrl(bool isIncome)
    {
        return isIncome ? "api/incomes" : "api/fixed-costs";
    }

    private static object ToBody(Expense expense)
    {
        return new
        {
            amount = expense.Amount,
            category = expense.Category,
            date = expense.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            note = expense.Note
        };
    }

    private static object ToBody(BudgetItem item)
    {
        string startMonth = item.StartMonth.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        if (item.IsIncome)
        {
            return new { source = item.Name, amount = item.Amount, startMonth = startMonth, isRepeating = item.IsRepeating };
        }

        return new { name = item.Name, amount = item.Amount, startMonth = startMonth, isRepeating = item.IsRepeating };
    }

    private async Task<string?> GetTokenAsync()
    {
        if (_token == null)
        {
            try
            {
                _token = await SecureStorage.Default.GetAsync("token");
            }
            catch (Exception)
            {
            }
        }

        return _token;
    }

    // GET request. Returns null when something went wrong.
    private async Task<T?> GetAsync<T>(string url)
    {
        HttpResponseMessage? response = await SendRequestAsync(HttpMethod.Get, url, null);

        if (response == null)
        {
            return default;
        }

        return await response.Content.ReadFromJsonAsync<T>(_jsonOptions);
    }

    // POST, PUT or DELETE. Returns true when it worked.
    private async Task<bool> SendAsync(HttpMethod method, string url, object? body)
    {
        HttpResponseMessage? response = await SendRequestAsync(method, url, body);

        return response != null;
    }

    // Sends the request with the login token and shows a message when something goes wrong (Design 4.4)
    private async Task<HttpResponseMessage?> SendRequestAsync(HttpMethod method, string url, object? body)
    {
        try
        {
            HttpRequestMessage request = new HttpRequestMessage(method, url);

            string? token = await GetTokenAsync();
            if (token != null)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            if (body != null)
            {
                request.Content = JsonContent.Create(body, options: _jsonOptions);
            }

            HttpResponseMessage response = await _httpClient.SendAsync(request);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                await LogoutAsync();
                await Shell.Current.DisplayAlert("Logged out", "Please log in again.", "OK");
                await Shell.Current.GoToAsync("//LoginPage");
                return null;
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                await Shell.Current.DisplayAlert("Not found", "This item no longer exists.", "OK");
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                await Shell.Current.DisplayAlert("Error", "The server did not accept the input.", "OK");
                return null;
            }

            return response;
        }
        catch (Exception)
        {
            await Shell.Current.DisplayAlert("Error", "Service not available, try again later", "OK");
            return null;
        }
    }

    // ---------- Shapes of the API answers ----------

    private class LoginResult
    {
        public string Token { get; set; } = "";
    }

    private class ExpenseList
    {
        public List<Expense> Items { get; set; } = new();
    }

    private class BudgetItemList
    {
        public List<ApiBudgetItem> Items { get; set; } = new();
    }

    private class ApiBudgetItem
    {
        public int Id { get; set; }
        public string Source { get; set; } = "";
        public string Name { get; set; } = "";
        public decimal Amount { get; set; }
        public bool IsRepeating { get; set; }
        public DateTime StartMonth { get; set; }
        public DateTime? EndMonth { get; set; }
    }
}