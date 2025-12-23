using Microsoft.AspNetCore.Mvc;
using BankAccountAPI.Models;
using BankAccountAPI.Services;
using System.Collections.Generic;
using BankAccountAPI.Builders; // Add this if BankAccountBuilder is in the Builders namespace
using System;

namespace BankAccountAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BankAccountController : ControllerBase
    {
        private readonly IBankAccountService _bankAccountService;

        public BankAccountController(IBankAccountService bankAccountService)
        {
            _bankAccountService = bankAccountService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<BankAccount>> GetAllAccounts()
        {
            var accounts = _bankAccountService.GetAllAccounts();
            return Ok(accounts);
        }

        [HttpGet("{id}")]
        public ActionResult<BankAccount> GetAccountById(int id)
        {
            var account = _bankAccountService.GetAccountById(id);
            if (account == null)
            {
                return NotFound();
            }
            return Ok(account);
        }

        [HttpGet("search")]
        public ActionResult<IEnumerable<BankAccount>> SearchAccountsByName([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest("Name parameter is required and cannot be empty.");
            }

            var accounts = _bankAccountService.SearchAccountsByName(name);
            return Ok(accounts);
        }

        [HttpPost("build")]
        public IActionResult CreateAccountWithBuilder()
        {
            var account = BankAccountBuilder.Create()
                .WithAccountNumber("ACC-001")
                .WithAccountHolder("John Doe")
                .WithBalance(1000.0m)
                .Build();

            _bankAccountService.CreateAccount(account);
            return CreatedAtAction(nameof(GetAccountById), new { id = account.Id }, account);
        }

        [HttpPost("transfer")]
        public IActionResult TransferFunds([FromBody] TransferRequest request)
        {
            try
            {
                var sourceAccount = _bankAccountService.GetAccountById(request.FromAccountId);
                var destinationAccount = _bankAccountService.GetAccountById(request.ToAccountId);

                if (sourceAccount == null || destinationAccount == null)
                {
                    return NotFound("One or both accounts not found.");
                }

                if (sourceAccount.Balance < request.Amount)
                {
                    return BadRequest("Insufficient funds.");
                }

                sourceAccount.Balance -= request.Amount;
                destinationAccount.Balance += request.Amount;

                _bankAccountService.UpdateAccount(sourceAccount);
                _bankAccountService.UpdateAccount(destinationAccount);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateAccount(int id, BankAccount account)
        {
            if (id != account.Id)
            {
                return BadRequest();
            }

            _bankAccountService.UpdateAccount(account);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteAccount(int id)
        {
            _bankAccountService.DeleteAccount(id);
            return NoContent();
        }
    }
}