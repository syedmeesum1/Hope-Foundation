# Hope Foundation (.NET 8 Blazor Single-Page App)

A responsive, single-page humanitarian & donation web application built **100% on ASP.NET Core Blazor (.NET 8)** — using C#, Razor components, and Vanilla CSS with zero custom JavaScript.

## Features

- **Warm Humanitarian Theme:** Espresso brown (`#3B2215` / `#3E2417`), coffee & saddle brown (`#69452A` / `#7F5736`), caramel (`#AF7E57`), and warm parchment/ivory (`#EFE1CF` / `#FBF2E9`) palette with editorial serif typography.
- **Donation with Concern Categories:**
  - Interactive category list & synchronized dropdown allowing donors to select their exact concern section before paying, including **Children Welfare Activity**, **Disabled Person**, **Education & Scholarships**, **Healthcare & Medical Aid**, **Clean Water & Food Relief**, **Orphan Care & Shelter**, and **Other Welfare Cause** (custom concern input).
  - Full C# `DataAnnotations` validation, One-Time/Monthly frequency, preset & custom PKR amounts, payment channels (JazzCash, Easypaisa, Bank Transfer, Card), instant confirmation receipts (`HF-2026-XXXX`), and live-updating progress bars, impact stats, and recent donations feed.
- **Other Partners Directory:**
  - Showcases **8 associated partner companies** with custom vector logos, sector badges, pure C# sector filtering, and an interactive partner impact spotlight.
- **Fully Responsive:** Tested across Mobile (`375px`), Tablet (`768px`), and Desktop (`1280px`) with a pure C# collapsible mobile navigation menu.

## Running Locally

```bash
dotnet restore
dotnet run
```

Then open the URL printed in the terminal (default `http://localhost:5236`).
