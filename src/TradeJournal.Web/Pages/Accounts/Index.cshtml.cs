using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TradeJournal.Core;
using TradeJournal.Core.Exceptions;
using TradeJournal.Core.Repositories;
using TradeJournal.Core.Rules;

namespace TradeJournal.Web.Pages.Accounts;

public class IndexModel : PageModel
{
    private readonly IAccountRepository _repository;

    public IndexModel(IAccountRepository repository)
    {
        _repository = repository;
    }

    public IReadOnlyList<Account> Accounts { get; private set; } = Array.Empty<Account>();

    public string? Error { get; private set; }

    [BindProperty]
    public string Name { get; set; } = string.Empty;

    [BindProperty]
    public string StartingBalanceText { get; set; } = string.Empty;

    [BindProperty]
    public string PresetKey { get; set; } = string.Empty;

    public void OnGet()
    {
        Accounts = _repository.GetAll();
    }

    public IActionResult OnPost()
    {
        TopstepSize? preset = null;
        decimal balance;

        if (!string.IsNullOrEmpty(PresetKey))
        {
            if (!Enum.TryParse<TopstepSize>(PresetKey, out var size) || !Enum.IsDefined(size))
            {
                return ShowError("Nieznany preset konta.");
            }

            preset = size;
            balance = TopstepPreset.StartingBalance(size);
        }
        else if (!MoneyParser.TryParse(StartingBalanceText, out balance))
        {
            return ShowError("Saldo początkowe musi być liczbą, np. 50000 lub 50000,50.");
        }

        try
        {
            _repository.Add(new Account(Name, balance, preset));
            return RedirectToPage();
        }
        catch (Exception ex) when (ex is InvalidAccountException or DuplicateAccountException)
        {
            return ShowError(ex.Message);
        }
    }

    public IActionResult OnPostDelete(Guid id)
    {
        _repository.Remove(id);
        return RedirectToPage();
    }

    private IActionResult ShowError(string message)
    {
        Error = message;
        Accounts = _repository.GetAll();
        return Page();
    }
}