using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using StudentBudgetApp.Api.Dtos;

namespace StudentBudgetApp.Tests;

public class ApiTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;
    private readonly JsonSerializerOptions _jsonOptions;

    public ApiTests(ApiFactory factory)
    {
        _factory = factory;

        _jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        _jsonOptions.Converters.Add(new JsonStringEnumConverter());
    }

    [Fact]
    public async Task Register_ThenLogin_GivesToken()
    {
        HttpClient client = _factory.CreateClient();
        string email = NewEmail();

        HttpResponseMessage register = await client.PostAsJsonAsync("/api/auth/register",
            new { name = "Test", email = email, password = "student123" });
        HttpResponseMessage login = await client.PostAsJsonAsync("/api/auth/login",
            new { email = email, password = "student123" });
        LoginResponse? body = await login.Content.ReadFromJsonAsync<LoginResponse>(_jsonOptions);

        Assert.Equal(HttpStatusCode.Created, register.StatusCode);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        Assert.False(string.IsNullOrEmpty(body!.Token));
    }

    [Fact]
    public async Task Register_SameEmailTwice_Returns409()
    {
        HttpClient client = _factory.CreateClient();
        string email = NewEmail();

        await client.PostAsJsonAsync("/api/auth/register", new { name = "Test", email = email, password = "student123" });
        HttpResponseMessage second = await client.PostAsJsonAsync("/api/auth/register",
            new { name = "Test", email = email, password = "student123" });

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        HttpClient client = _factory.CreateClient();
        string email = NewEmail();

        await client.PostAsJsonAsync("/api/auth/register", new { name = "Test", email = email, password = "student123" });
        HttpResponseMessage login = await client.PostAsJsonAsync("/api/auth/login",
            new { email = email, password = "wrong1234" });

        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
    }

    [Fact]
    public async Task Expenses_WithoutToken_Returns401()
    {
        HttpClient client = _factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync("/api/expenses");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateExpense_ThenGetIt_ReturnsSameExpense()
    {
        HttpClient client = await CreateLoggedInClientAsync();

        HttpResponseMessage created = await client.PostAsJsonAsync("/api/expenses",
            new { amount = 4.50, category = "Leisure", date = Today(), note = "Coffee" });
        ExpenseResponse? expense = await created.Content.ReadFromJsonAsync<ExpenseResponse>(_jsonOptions);

        HttpResponseMessage get = await client.GetAsync("/api/expenses/" + expense!.Id);
        ExpenseResponse? loaded = await get.Content.ReadFromJsonAsync<ExpenseResponse>(_jsonOptions);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(4.50m, loaded!.Amount);
        Assert.Equal("Coffee", loaded.Note);
    }

    [Fact]
    public async Task CreateExpense_InTheFuture_Returns400()
    {
        HttpClient client = await CreateLoggedInClientAsync();

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/expenses",
            new { amount = 4.50, category = "Leisure", date = "2030-01-01" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // Risk S-01: a student cannot read or delete another student's expense
    [Fact]
    public async Task ExpenseOfAnotherStudent_Returns404()
    {
        HttpClient owner = await CreateLoggedInClientAsync();
        HttpClient otherStudent = await CreateLoggedInClientAsync();

        HttpResponseMessage created = await owner.PostAsJsonAsync("/api/expenses",
            new { amount = 10, category = "Groceries", date = Today() });
        ExpenseResponse? expense = await created.Content.ReadFromJsonAsync<ExpenseResponse>(_jsonOptions);

        HttpResponseMessage get = await otherStudent.GetAsync("/api/expenses/" + expense!.Id);
        HttpResponseMessage delete = await otherStudent.DeleteAsync("/api/expenses/" + expense.Id);
        HttpResponseMessage ownerGet = await owner.GetAsync("/api/expenses/" + expense.Id);

        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, ownerGet.StatusCode);
    }

    [Fact]
    public async Task Dashboard_UsesIncomeFixedCostsAndExpenses()
    {
        HttpClient client = await CreateLoggedInClientAsync();
        string thisMonth = DateTime.UtcNow.ToString("yyyy-MM") + "-01";

        await client.PostAsJsonAsync("/api/incomes",
            new { source = "Allowance", amount = 600, startMonth = thisMonth, isRepeating = true });
        await client.PostAsJsonAsync("/api/fixed-costs",
            new { name = "Rent", amount = 450, startMonth = thisMonth, isRepeating = true });
        await client.PostAsJsonAsync("/api/expenses",
            new { amount = 10, category = "Groceries", date = Today() });

        DashboardResponse? dashboard = await client.GetFromJsonAsync<DashboardResponse>("/api/dashboard", _jsonOptions);

        Assert.Equal(150m, dashboard!.Budget.Disposable);
        Assert.Equal(140m, dashboard.Budget.Remaining);
    }

    // Registers a new student, logs in and puts the token on the client
    private async Task<HttpClient> CreateLoggedInClientAsync()
    {
        HttpClient client = _factory.CreateClient();
        string email = NewEmail();

        await client.PostAsJsonAsync("/api/auth/register", new { name = "Test", email = email, password = "student123" });
        HttpResponseMessage login = await client.PostAsJsonAsync("/api/auth/login",
            new { email = email, password = "student123" });
        LoginResponse? body = await login.Content.ReadFromJsonAsync<LoginResponse>(_jsonOptions);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body!.Token);

        return client;
    }

    // Every test uses its own new student, so the tests do not affect each other
    private static string NewEmail()
    {
        return "test-" + Guid.NewGuid() + "@example.com";
    }

    private static string Today()
    {
        return DateTime.UtcNow.ToString("yyyy-MM-dd");
    }
}