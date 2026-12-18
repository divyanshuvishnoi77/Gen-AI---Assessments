using Microsoft.EntityFrameworkCore;
using SmeErp.Application.Abstractions.Identity;
using SmeErp.Application.Abstractions.Persistence;
using SmeErp.Application.Common;
using SmeErp.Application.Settings;
using SmeErp.Domain.Entities;
using SmeErp.Shared.Constants;

namespace SmeErp.Infrastructure.Settings;

public class CompanySettingsService : ICompanySettingsService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CompanySettingsService(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<ServiceResult<CompanySettingsDto>> GetAsync(CancellationToken cancellationToken = default)
    {
        if (!_currentUser.CompanyId.HasValue)
        {
            return ServiceResult<CompanySettingsDto>.Failure("Company context is not available.");
        }

        var settingsId = _currentUser.CompanyId.Value;
        var entity = await _context.CompanySettings.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == settingsId, cancellationToken);

        if (entity is null)
        {
            return ServiceResult<CompanySettingsDto>.Success(
                CompanySettingsDefaults.Create(settingsId));
        }

        return ServiceResult<CompanySettingsDto>.Success(Map(entity));
    }

    public async Task<ServiceResult<CompanySettingsDto>> UpdateAsync(
        CompanySettingsUpdateDto model,
        CancellationToken cancellationToken = default)
    {
        if (!_currentUser.CompanyId.HasValue)
        {
            return ServiceResult<CompanySettingsDto>.Failure("Company context is not available.");
        }

        model = CompanySettingsNormalizer.Normalize(model);
        var validation = CompanySettingsValidator.ValidateUpdate(model);
        if (!validation.Succeeded)
        {
            return ServiceResult<CompanySettingsDto>.Failure(validation.Errors.ToArray());
        }

        var settingsId = _currentUser.CompanyId.Value;
        var entity = await _context.CompanySettings
            .FirstOrDefaultAsync(s => s.Id == settingsId, cancellationToken);

        if (entity is null)
        {
            entity = new CompanySettings { Id = settingsId };
            _context.CompanySettings.Add(entity);
        }

        Apply(entity, model);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult<CompanySettingsDto>.Success(Map(entity));
    }

    private static void Apply(CompanySettings entity, CompanySettingsUpdateDto model)
    {
        entity.CompanyName = model.CompanyName;
        entity.Tagline = model.Tagline;
        entity.AddressLine1 = model.AddressLine1;
        entity.AddressLine2 = model.AddressLine2;
        entity.City = model.City;
        entity.State = model.State;
        entity.PostalCode = model.PostalCode;
        entity.Country = model.Country;
        entity.Gstin = model.Gstin;
        entity.Pan = model.Pan;
        entity.Phone = model.Phone;
        entity.Email = model.Email;
        entity.Website = model.Website;
        entity.DefaultQuotationTerms = model.DefaultQuotationTerms ?? string.Empty;
        entity.FooterText = model.FooterText;
        entity.PrimaryColorHex = model.PrimaryColorHex
            ?? CompanySettingsDefaults.DefaultPrimaryColorHex;
    }

    internal static CompanySettingsDto Map(CompanySettings entity) =>
        new(
            entity.Id,
            entity.CompanyName,
            entity.Tagline,
            entity.AddressLine1,
            entity.AddressLine2,
            entity.City,
            entity.State,
            entity.PostalCode,
            entity.Country,
            entity.Gstin,
            entity.Pan,
            entity.Phone,
            entity.Email,
            entity.Website,
            entity.DefaultQuotationTerms,
            entity.FooterText,
            entity.PrimaryColorHex,
            entity.DefaultTaxPercent);
}