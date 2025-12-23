using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using BankAccountUI.Models;
using System.Linq;
using System;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace BankAccountUI.Pages
{
    public class BankAccountsModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<BankAccountsModel> _logger;

        public BankAccountsModel(IHttpClientFactory httpClientFactory, ILogger<BankAccountsModel> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public List<BankAccount> BankAccounts { get; set; } = new List<BankAccount>();
        public List<BankAccount> FilteredBankAccounts { get; set; } = new List<BankAccount>();

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string FilterOption { get; set; } = "all"; // all, today, this-week

        [TempData]
        public string? StatusMessage { get; set; }

        public async Task OnGetAsync()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("BankAccountAPI");
                var response = await client.GetAsync("");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    BankAccounts = JsonSerializer.Deserialize<List<BankAccount>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<BankAccount>();

                    // Apply filters
                    FilteredBankAccounts = ApplyFilters(BankAccounts);
                }
                else
                {
                    _logger.LogError($"Failed to fetch bank accounts. Status: {response.StatusCode}");
                    BankAccounts = new List<BankAccount>();
                    FilteredBankAccounts = new List<BankAccount>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching bank accounts");
                BankAccounts = new List<BankAccount>();
                FilteredBankAccounts = new List<BankAccount>();
            }
        }

        private List<BankAccount> ApplyFilters(List<BankAccount> accounts)
        {
            var filtered = accounts;

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                filtered = filtered.Where(a =>
                    a.AccountHolderName.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    a.AccountNumber.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Apply date filter
            switch (FilterOption.ToLower())
            {
                case "today":
                    filtered = filtered.Where(a => a.CreatedDate.Date == DateTime.Today).ToList();
                    break;
                case "this-week":
                    var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                    var endOfWeek = startOfWeek.AddDays(7);
                    filtered = filtered.Where(a => a.CreatedDate.Date >= startOfWeek && a.CreatedDate.Date < endOfWeek).ToList();
                    break;
                case "all":
                default:
                    // No additional filtering
                    break;
            }

            return filtered;
        }

        public int GetTotalAccounts() => BankAccounts.Count;
        public int GetFilteredCount() => FilteredBankAccounts.Count;
        public decimal GetTotalBalance() => FilteredBankAccounts.Sum(a => a.Balance);
        public int GetTodayAccountsCount() => BankAccounts.Count(a => a.CreatedDate.Date == DateTime.Today);
    }
}
