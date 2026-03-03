using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Feedback.Application.Interfaces;
using Feedback.Domain.Enums;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Feedback.Web.Pages;

[Authorize]
public sealed class IndexModel(IAssessmentService assessmentService, IFeedbackService feedbackService) : PageModel
{
    private static readonly string[] DisagreementReasonValues =
    [
        "Questions were unclear",
        "Scoring criteria seems unfair",
        "Missing context in evaluation",
        "Expected score should be higher",
        "Expected score should be lower",
        "Other"
    ];

    [BindProperty]
    public FeedbackInputModel Input { get; set; } = new();

    public string Username { get; private set; } = string.Empty;

    public int Score { get; private set; }

    [TempData]
    public string? SuccessMessage { get; set; }

    public IReadOnlyList<SelectListItem> DisagreementOptions =>
        DisagreementReasonValues
            .Select(option => new SelectListItem
            {
                Text = option,
                Value = option,
                Selected = Input.SelectedDisagreementReasons.Contains(option)
            })
            .ToList();

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var username = User.FindFirstValue(ClaimTypes.Name);
        if (string.IsNullOrWhiteSpace(username))
        {
            return RedirectToPage("/Login");
        }

        Username = username;
        Score = await GetScoreAsync(username, cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var username = User.FindFirstValue(ClaimTypes.Name);
        if (string.IsNullOrWhiteSpace(username))
        {
            return RedirectToPage("/Login");
        }

        Username = username;
        Score = await GetScoreAsync(username, cancellationToken);

        if (Input.Agreement == ScoreAgreement.Disagree)
        {
            if (Input.SelectedDisagreementReasons.Count == 0)
            {
                ModelState.AddModelError(nameof(Input.SelectedDisagreementReasons), "Select at least one reason for disagreement.");
            }

            if (string.IsNullOrWhiteSpace(Input.Reason))
            {
                ModelState.AddModelError(nameof(Input.Reason), "Justification is required when you disagree.");
            }
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var selectedReasons = Input.SelectedDisagreementReasons
            .Where(DisagreementReasonValues.Contains)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        await feedbackService.SubmitAsync(
            username,
            Score,
            Input.Agreement!.Value,
            selectedReasons,
            Input.Reason ?? string.Empty,
            cancellationToken);

        Input = new FeedbackInputModel();
        SuccessMessage = "Thanks! Your feedback has been submitted.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostLogoutAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToPage("/Login");
    }

    private async Task<int> GetScoreAsync(string username, CancellationToken cancellationToken)
    {
        var score = await assessmentService.GetScoreAsync(username, cancellationToken);
        return score ?? 0;
    }

    public sealed class FeedbackInputModel
    {
        [Required]
        public ScoreAgreement? Agreement { get; set; }

        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;

        public List<string> SelectedDisagreementReasons { get; set; } = [];
    }
}