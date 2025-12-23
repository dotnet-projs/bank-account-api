using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace BankAccountUI.Pages
{
    public class AddAccountModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<AddAccountModel> _logger;

        public AddAccountModel(IHttpClientFactory httpClientFactory, ILogger<AddAccountModel> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        [BindProperty]
        public NewBankAccount NewAccount { get; set; } = new();

        [TempData]
        public string? StatusMessage { get; set; }

        public void OnGet()
        {
            // Initialize form
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var client = _httpClientFactory.CreateClient("BankAccountAPI");
                var response = await client.PostAsJsonAsync("", NewAccount);

                if (response.IsSuccessStatusCode)
                {
                    StatusMessage = "Account created successfully!";
                    return RedirectToPage("/BankAccounts");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", $"Failed to create account: {errorContent}");
                    return Page();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating bank account");
                ModelState.AddModelError("", "An error occurred while creating the account. Please try again.");
                return Page();
            }
        }
    }

    public class NewBankAccount
    {
        [Required(ErrorMessage = "Account number is required")]
        [Display(Name = "Account Number")]
        public string AccountNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Account holder name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Account holder name must be between 2 and 100 characters")]
        [Display(Name = "Account Holder Name")]
        public string AccountHolderName { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "Initial balance must be non-negative")]
        [Display(Name = "Initial Balance")]
        public decimal Balance { get; set; } = 0;
    }
}

