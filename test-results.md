# Test results — SME ERP

| Field | Value |
|-------|--------|
| **Run date** | 2026-12-18 15:24 IST (Asia/Calcutta) |
| **Environment** | Linux agent VM; .NET SDK **6.0.428** (`dotnet --version`) |
| **Command** | `dotnet test` (solution `SmeErp.sln`, project `tests/SmeErp.Application.Tests`) |
| **Build** | **Succeeded** (0 warnings, 0 errors) |

## Summary

| Total | Passed | Failed | Skipped |
|-------|--------|--------|---------|
| **19** | **19** | **0** | **0** |

```
Passed!  - Failed: 0, Passed: 19, Skipped: 0, Total: 19, Duration: ~211 ms
```

## Mandatory assessment tests (highlighted)

| Test | Status | What it proves |
|------|--------|----------------|
| **`QuotationCalculation_two_lines_discount_before_gst_matches_header_totals`** | PASS | Real `QuotationCalculator`: discount on gross, GST on taxable; header `Subtotal` = Σ taxable (230.00); `TotalAmount` = 268.40 |
| **`QuotationCalculation_rounding_edge_qty_three_unit_33_33_gst_18_away_from_zero`** | PASS | 2dp `AwayFromZero` tax on 99.99 × 18% → 18.00; line total 117.99 |
| **`SettingsDefaults_PdfContext_parse_hex_uses_settings_colour_not_generic_fallback`** | PASS | `ParseHexColor` uses settings `#1A2B3C`, not generic fallback |
| **`SettingsDefaults_PdfContext_builds_pdf_from_defaults_customised_branding`** | PASS | PDF builds from customised settings (name, GSTIN, PAN, footer, colour) via real `QuotationPdfBuilder` |
| **`SettingsDefaults_validator_rejects_invalid_primary_color_hex`** | PASS | Invalid hex rejected (complements existing defaults/normaliser tests in `CompanySettingsValidatorTests`) |

Supporting settings defaults coverage (also PASS): `Defaults_factory_uses_expected_primary_color`, `Normalize_uppercases_gstin_pan_and_hex`, `ValidateUpdate_rejects_invalid_gstin_and_accepts_normalized_pan`.

## All tests by class

| Test class | Test case | Status |
|------------|-----------|--------|
| `CompanySettingsPdfContextTests` | `SettingsDefaults_PdfContext_parse_hex_uses_settings_colour_not_generic_fallback` | PASS |
| `CompanySettingsPdfContextTests` | `SettingsDefaults_PdfContext_builds_pdf_from_defaults_customised_branding` | PASS |
| `CompanySettingsPdfContextTests` | `SettingsDefaults_validator_rejects_invalid_primary_color_hex` | PASS |
| `CompanySettingsValidatorTests` | `Defaults_factory_uses_expected_primary_color` | PASS |
| `CompanySettingsValidatorTests` | `ValidateUpdate_rejects_invalid_gstin_and_accepts_normalized_pan` | PASS |
| `CompanySettingsValidatorTests` | `Normalize_uppercases_gstin_pan_and_hex` | PASS |
| `DashboardKpiPeriodsTests` | `GetCurrentUtcMonthRange_returns_exclusive_end` | PASS |
| `DashboardKpiPeriodsTests` | `IsUtcCalendarToday_compares_utc_dates_only` | PASS |
| `PlaceholderTests` | `ServiceResult_Success_HasNoErrors` | PASS |
| `QuotationCalculatorTests` | `QuotationCalculation_two_lines_discount_before_gst_matches_header_totals` | PASS |
| `QuotationCalculatorTests` | `QuotationCalculation_rounding_edge_qty_three_unit_33_33_gst_18_away_from_zero` | PASS |
| `QuotationPdfBuilderTests` | `Build_produces_non_empty_pdf_bytes` | PASS |
| `SearchQueryRulesTests` | `IsQueryTooShort_enforces_minimum_length` (6 cases) | PASS |
| `SearchQueryRulesTests` | `NormalizeQuery_trims_whitespace` | PASS |

## Limitations (honest)

- **Unit tests only** — no EF Core / LocalDB integration tests in CI on Linux (LocalDB unavailable).
- PDF tests assert successful render and `%PDF` header bytes, not visual layout or embedded text extraction.
- **Windows smoke still recommended:** login, Settings colour → navbar + PDF, search 2+ chars, dashboard KPIs against a real database.