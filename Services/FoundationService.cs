using HopeFoundation.Models;

namespace HopeFoundation.Services;

public sealed class FoundationService
{
    private readonly object _syncLock = new();
    private readonly List<DonationCategory> _categories;
    private readonly List<PartnerCompany> _partners;
    private readonly List<DonationReceipt> _recentDonations;

    private int _livesImpacted = 12500;
    private int _projectsCompleted = 350;
    private int _donorsWorldwide = 8200;
    private readonly int _areasServed = 25;
    private int _receiptSequence = 1042;

    public FoundationService()
    {
        _categories =
        [
            new DonationCategory
            {
                Id = "children-welfare",
                Name = "Children Welfare Activity",
                ShortTag = "Primary Need",
                Description = "Daily warm meals, safe community learning hubs, school kits, and protective care for underprivileged children.",
                ImpactNote = "PKR 1,000 provides nutritious meals and school supplies for a child for one week.",
                IconKey = "children",
                TargetAmountPkr = 2_500_000m,
                RaisedAmountPkr = 1_940_000m,
                BeneficiariesCount = 4280
            },
            new DonationCategory
            {
                Id = "disabled-person",
                Name = "Disabled Person",
                ShortTag = "High Priority",
                Description = "Custom wheelchairs, hearing and mobility aids, physiotherapy sessions, and dignified vocational skills support.",
                ImpactNote = "PKR 5,000 funds essential mobility support and monthly rehabilitation therapy.",
                IconKey = "accessibility",
                TargetAmountPkr = 1_800_000m,
                RaisedAmountPkr = 1_315_000m,
                BeneficiariesCount = 1640
            },
            new DonationCategory
            {
                Id = "education-scholarships",
                Name = "Education & Scholarships",
                ShortTag = "Future Builders",
                Description = "Tuition sponsorships, textbooks, uniforms, and digital classroom access for promising students from low-income families.",
                ImpactNote = "PKR 2,000 covers a full month of tuition and study materials for one student.",
                IconKey = "education",
                TargetAmountPkr = 2_000_000m,
                RaisedAmountPkr = 1_520_000m,
                BeneficiariesCount = 2910
            },
            new DonationCategory
            {
                Id = "healthcare-medical",
                Name = "Healthcare & Medical Aid",
                ShortTag = "Life Saving",
                Description = "Free mobile health camps, maternal care, essential medicines, and urgent hospital treatment for rural families.",
                ImpactNote = "PKR 2,500 sponsors a full family medical checkup and prescription kit.",
                IconKey = "medical",
                TargetAmountPkr = 3_000_000m,
                RaisedAmountPkr = 2_210_000m,
                BeneficiariesCount = 3190
            },
            new DonationCategory
            {
                Id = "water-food",
                Name = "Clean Water & Food Relief",
                ShortTag = "Essential Aid",
                Description = "Solar-powered clean water filtration plants and monthly family ration packs across drought-affected communities.",
                ImpactNote = "PKR 5,000 delivers a complete monthly ration basket for a family of five.",
                IconKey = "water",
                TargetAmountPkr = 2_200_000m,
                RaisedAmountPkr = 1_785_000m,
                BeneficiariesCount = 5420
            },
            new DonationCategory
            {
                Id = "orphan-care",
                Name = "Orphan Care & Shelter",
                ShortTag = "Safe Homes",
                Description = "Family-style shelter, mentorship, healthcare, and holistic upbringing for orphaned and vulnerable youth.",
                ImpactNote = "PKR 3,500 supports safe housing, clothing, and mentoring for an orphan child.",
                IconKey = "shelter",
                TargetAmountPkr = 1_900_000m,
                RaisedAmountPkr = 1_460_000m,
                BeneficiariesCount = 890
            },
            new DonationCategory
            {
                Id = "other",
                Name = "Other Welfare Cause",
                ShortTag = "Custom Section",
                Description = "Choose a specific community initiative or let our field team allocate your contribution where urgency is greatest.",
                ImpactNote = "100% of custom welfare donations are audited and routed to verified local cases.",
                IconKey = "other",
                TargetAmountPkr = 1_000_000m,
                RaisedAmountPkr = 680_000m,
                BeneficiariesCount = 620,
                IsCustomOption = true
            }
        ];

        _partners =
        [
            new PartnerCompany
            {
                Id = "indus-medcare",
                Name = "Indus MedCare Systems",
                Sector = "Healthcare Partner",
                FilterGroup = "Healthcare & Disability",
                Tagline = "Diagnostic equipment & rural mobile clinics",
                ContributionSummary = "Supplies portable diagnostic units and essential medicines for 45+ annual free medical camps.",
                PartnerSinceYear = 2019,
                LogoKey = "indus-medcare",
                WebsiteDisplay = "indusmedcare.org"
            },
            new PartnerCompany
            {
                Id = "carestep-mobility",
                Name = "CareStep Mobility Co.",
                Sector = "Disability Support",
                FilterGroup = "Healthcare & Disability",
                Tagline = "Wheelchairs, prosthetics & rehabilitation gear",
                ContributionSummary = "Co-manufactures and subsidizes over 600 custom wheelchairs and mobility aids yearly for Disabled Person programs.",
                PartnerSinceYear = 2020,
                LogoKey = "carestep-mobility",
                WebsiteDisplay = "carestepmobility.pk"
            },
            new PartnerCompany
            {
                Id = "crescent-logistics",
                Name = "Crescent Logistics Group",
                Sector = "Relief & Supply Chain",
                FilterGroup = "Education & Relief",
                Tagline = "Nationwide zero-fee humanitarian freight",
                ContributionSummary = "Operates dedicated cold-chain and dry-goods trucks delivering ration packs to 25 districts at zero freight cost.",
                PartnerSinceYear = 2018,
                LogoKey = "crescent-logistics",
                WebsiteDisplay = "crescentlogistics.com"
            },
            new PartnerCompany
            {
                Id = "al-meezan-community",
                Name = "Al-Meezan Community Bank",
                Sector = "Financial & Audit Partner",
                FilterGroup = "Corporate & Finance",
                Tagline = "Fee-free donation rails & transparent escrow",
                ContributionSummary = "Waives all processing fees on charitable transfers and co-publishes quarterly third-party transparency reports.",
                PartnerSinceYear = 2017,
                LogoKey = "al-meezan",
                WebsiteDisplay = "almeezancommunity.pk"
            },
            new PartnerCompany
            {
                Id = "vanguard-edutech",
                Name = "Vanguard EduTech Labs",
                Sector = "Education Partner",
                FilterGroup = "Education & Relief",
                Tagline = "Smart classrooms & youth learning tablets",
                ContributionSummary = "Equips Children Welfare Activity learning centers with solar-charged tablets and bilingual STEM curricula.",
                PartnerSinceYear = 2021,
                LogoKey = "vanguard-edutech",
                WebsiteDisplay = "vanguardedutech.io"
            },
            new PartnerCompany
            {
                Id = "harbor-foods",
                Name = "Harbor Foods International",
                Sector = "Child Nutrition Partner",
                FilterGroup = "Education & Relief",
                Tagline = "Fortified grains & school meal supply",
                ContributionSummary = "Matches every 10 donated meal packs with fortified staples for school nutrition drives across Sindh and Punjab.",
                PartnerSinceYear = 2020,
                LogoKey = "harbor-foods",
                WebsiteDisplay = "harborfoods.com"
            },
            new PartnerCompany
            {
                Id = "paksolar-energy",
                Name = "PakSolar Energy Corp",
                Sector = "Clean Water & Energy",
                FilterGroup = "Corporate & Finance",
                Tagline = "Solar pumping & off-grid filtration plants",
                ContributionSummary = "Installs and maintains solar arrays powering 38 community clean water wells and clinics.",
                PartnerSinceYear = 2022,
                LogoKey = "paksolar",
                WebsiteDisplay = "paksolarenergy.pk"
            },
            new PartnerCompany
            {
                Id = "horizon-civic",
                Name = "Horizon Civic Ventures",
                Sector = "Corporate Sponsor",
                FilterGroup = "Corporate & Finance",
                Tagline = "Annual matching grants & volunteer fellowships",
                ContributionSummary = "Provides PKR 1-for-1 corporate matching during Ramadan and back-to-school welfare campaigns.",
                PartnerSinceYear = 2019,
                LogoKey = "horizon-civic",
                WebsiteDisplay = "horizoncivic.org"
            }
        ];

        _recentDonations =
        [
            new DonationReceipt
            {
                ReferenceNumber = "HF-2026-1041",
                TimestampUtc = DateTime.UtcNow.AddMinutes(-18),
                CategoryId = "children-welfare",
                CategoryName = "Children Welfare Activity",
                Frequency = "Monthly",
                AmountPkr = 5000m,
                PaymentMethod = "JazzCash",
                DonorDisplayName = "Amina Tariq",
                DonorEmail = "amina@example.com",
                DonorNote = "For school kits and warm meals."
            },
            new DonationReceipt
            {
                ReferenceNumber = "HF-2026-1040",
                TimestampUtc = DateTime.UtcNow.AddHours(-1),
                CategoryId = "disabled-person",
                CategoryName = "Disabled Person",
                Frequency = "One-Time",
                AmountPkr = 10000m,
                PaymentMethod = "Bank Transfer",
                DonorDisplayName = "Bilal Ahmed",
                DonorEmail = "bilal@example.com",
                DonorNote = "Towards wheelchair support."
            },
            new DonationReceipt
            {
                ReferenceNumber = "HF-2026-1039",
                TimestampUtc = DateTime.UtcNow.AddHours(-3),
                CategoryId = "water-food",
                CategoryName = "Clean Water & Food Relief",
                Frequency = "One-Time",
                AmountPkr = 2000m,
                PaymentMethod = "Easypaisa",
                DonorDisplayName = "Kind Donor",
                DonorEmail = "donor@example.com"
            }
        ];
    }

    public IReadOnlyList<DonationCategory> GetCategories()
    {
        lock (_syncLock)
        {
            return _categories.ToList();
        }
    }

    public DonationCategory? GetCategoryById(string id)
    {
        lock (_syncLock)
        {
            return _categories.FirstOrDefault(c => string.Equals(c.Id, id, StringComparison.OrdinalIgnoreCase));
        }
    }

    public IReadOnlyList<PartnerCompany> GetPartners(string? filterGroup = null)
    {
        lock (_syncLock)
        {
            if (string.IsNullOrWhiteSpace(filterGroup) || string.Equals(filterGroup, "All Partners", StringComparison.OrdinalIgnoreCase))
            {
                return _partners.ToList();
            }

            return _partners
                .Where(p => string.Equals(p.FilterGroup, filterGroup, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }

    public IReadOnlyList<string> GetPartnerFilterGroups() =>
        ["All Partners", "Corporate & Finance", "Healthcare & Disability", "Education & Relief"];

    public IReadOnlyList<DonationReceipt> GetRecentDonations(int count = 5)
    {
        lock (_syncLock)
        {
            return _recentDonations.Take(count).ToList();
        }
    }

    public ImpactSummary GetImpactSummary()
    {
        lock (_syncLock)
        {
            return new ImpactSummary
            {
                LivesImpacted = _livesImpacted,
                ProjectsCompleted = _projectsCompleted,
                DonorsWorldwide = _donorsWorldwide,
                AreasServed = _areasServed
            };
        }
    }

    public DonationReceipt RecordDonation(DonationRequest request)
    {
        lock (_syncLock)
        {
            var category = _categories.FirstOrDefault(c => string.Equals(c.Id, request.CategoryId, StringComparison.OrdinalIgnoreCase))
                           ?? _categories[0];

            category.RaisedAmountPkr += request.AmountPkr;
            var addedLives = Math.Max(1, (int)(request.AmountPkr / 1000m));
            category.BeneficiariesCount += addedLives;

            _livesImpacted += addedLives;
            _donorsWorldwide += 1;

            var sequence = _receiptSequence++;
            var receipt = new DonationReceipt
            {
                ReferenceNumber = $"HF-2026-{sequence}",
                TimestampUtc = DateTime.UtcNow,
                CategoryId = category.Id,
                CategoryName = category.Name,
                CustomConcern = category.IsCustomOption ? request.CustomConcern?.Trim() : null,
                Frequency = request.Frequency,
                AmountPkr = request.AmountPkr,
                PaymentMethod = request.PaymentMethod,
                DonorDisplayName = request.IsAnonymous ? "Kind Donor (Anonymous)" : request.DonorName.Trim(),
                DonorEmail = request.DonorEmail.Trim(),
                DonorNote = string.IsNullOrWhiteSpace(request.DonorNote) ? null : request.DonorNote.Trim()
            };

            _recentDonations.Insert(0, receipt);
            if (_recentDonations.Count > 20)
            {
                _recentDonations.RemoveAt(_recentDonations.Count - 1);
            }

            return receipt;
        }
    }
}
