using System.ComponentModel.DataAnnotations;

namespace HopeFoundation.Models;

public sealed class DonationCategory
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string ShortTag { get; init; }
    public required string Description { get; init; }
    public required string ImpactNote { get; init; }
    public required string IconKey { get; init; }
    public decimal TargetAmountPkr { get; init; }
    public decimal RaisedAmountPkr { get; set; }
    public int BeneficiariesCount { get; set; }
    public bool IsCustomOption { get; init; }

    public int ProgressPercent =>
        TargetAmountPkr <= 0
            ? 100
            : (int)Math.Min(100, Math.Round((RaisedAmountPkr / TargetAmountPkr) * 100m));
}

public sealed class DonationRequest : IValidatableObject
{
    [Required(ErrorMessage = "Please select a concern category for your donation.")]
    public string CategoryId { get; set; } = "children-welfare";

    [StringLength(120, ErrorMessage = "Custom cause must be 120 characters or fewer.")]
    public string? CustomConcern { get; set; }

    [Required]
    public string Frequency { get; set; } = "One-Time";

    [Required(ErrorMessage = "Please enter a donation amount.")]
    [Range(100, 10_000_000, ErrorMessage = "Donation amount must be between PKR 100 and PKR 10,000,000.")]
    public decimal AmountPkr { get; set; } = 1000m;

    [Required(ErrorMessage = "Please select a payment method.")]
    public string PaymentMethod { get; set; } = "JazzCash";

    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 80 characters.")]
    public string DonorName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a valid email address for your receipt.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string DonorEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a contact phone number.")]
    [StringLength(24, MinimumLength = 7, ErrorMessage = "Please enter a valid phone number.")]
    public string DonorPhone { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "Note must be 250 characters or fewer.")]
    public string? DonorNote { get; set; }

    public bool IsAnonymous { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.Equals(CategoryId, "other", StringComparison.OrdinalIgnoreCase)
            && string.IsNullOrWhiteSpace(CustomConcern))
        {
            yield return new ValidationResult(
                "Please specify your concern section when choosing Other Welfare Cause.",
                new[] { nameof(CustomConcern) });
        }
    }
}

public sealed class DonationReceipt
{
    public required string ReferenceNumber { get; init; }
    public required DateTime TimestampUtc { get; init; }
    public required string CategoryId { get; init; }
    public required string CategoryName { get; init; }
    public string? CustomConcern { get; init; }
    public required string Frequency { get; init; }
    public required decimal AmountPkr { get; init; }
    public required string PaymentMethod { get; init; }
    public required string DonorDisplayName { get; init; }
    public required string DonorEmail { get; init; }
    public string? DonorNote { get; init; }
}

public sealed class PartnerCompany
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Sector { get; init; }
    public required string FilterGroup { get; init; }
    public required string Tagline { get; init; }
    public required string ContributionSummary { get; init; }
    public required int PartnerSinceYear { get; init; }
    public required string LogoKey { get; init; }
    public required string WebsiteDisplay { get; init; }
}

public sealed class ImpactSummary
{
    public int LivesImpacted { get; init; }
    public int ProjectsCompleted { get; init; }
    public int DonorsWorldwide { get; init; }
    public int AreasServed { get; init; }
}
