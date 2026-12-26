# Hope Foundation — Single-File `.NET` Page (`Donation.cshtml`)

A **100% self-contained, single-file ASP.NET Core Razor Page** (`.NET 8+`) implementing the **Donation (Concern Categories)** and **Other Partners** modules — pure C# + Razor + scoped CSS, with **zero custom JavaScript** and **zero external file dependencies**.

## Included in `Donation.cshtml`

- **Warm Espresso & Parchment Theme** matching the Hope Foundation design (CSS scoped under `.hf-root` so it does not clash with your main project's CSS).
- **Donation with Concern Categories:** Interactive list & synchronized `<select>` dropdown including **Children Welfare Activity**, **Disabled Person**, Education & Scholarships, Healthcare & Medical Aid, Clean Water & Food Relief, Orphan Care & Shelter, and **Other Welfare Cause** (custom concern input), plus C# validation, payment channels, live confirmation receipt, and live updating progress/stats.
- **Other Partners Directory:** **8 associated partner companies** with inline SVG logos, pure C# sector filtering, and partner impact spotlight.
- **Fully Responsive:** Mobile, Tablet, and Desktop layouts with a zero-JS mobile navigation menu.

## How to Integrate Into Your `.NET` Project

1. Copy **`Donation.cshtml`** into your ASP.NET Core project's **`Pages/`** folder.
2. Make sure Razor Pages are enabled in your `Program.cs` (default in ASP.NET Core):
   ```csharp
   builder.Services.AddRazorPages();
   // ...
   app.MapRazorPages();
   ```
3. Run the project and navigate to **`/Donation`**.
   - *(Optional)* To wrap this page inside your main site's shared navbar/footer, simply remove `Layout = null;` at the top of `Donation.cshtml`.
