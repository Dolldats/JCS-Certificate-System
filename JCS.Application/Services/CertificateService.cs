using JCS.Application.DTOs.Certificate;
using JCS.Application.Interfaces.Repositories;
using JCS.Application.Interfaces.Services;
using JCS.Domain.Entities;
using JCS.Domain.Enum;

namespace JCS.Application.Services;

public class CertificateService : ICertificateService
{
    private readonly ICertificateRepository _certificateRepository;

    public CertificateService(ICertificateRepository certificateRepository)
    {
        _certificateRepository = certificateRepository;
    }

    public async Task<CertificateDto?> GetByIdAsync(Guid id, CancellationToken token = default)
    {
        var certificate = await _certificateRepository.GetByIdAsync(id, token);
        if (certificate == null)
        {
            return null;
        }

        return new CertificateDto
        {
            Id = certificate.Id,
            CertificateNumber = certificate.CertificateNumber,
            ParticipantId = certificate.ParticipantId,
            ParticipantName = certificate.Participant != null ? certificate.Participant.FullName : null,
            ParticipantMembershipId = certificate.Participant != null ? certificate.Participant.MembershipId : null,
            ParticipantJamaat = certificate.Participant?.Jamaat,
            ParticipantDila = certificate.Participant?.Dila,
            ParticipantIlaqa = certificate.Participant?.Ilaqa,
            ParticipantAuxiliary = certificate.Participant?.Auxiliary,
            EventId = certificate.EventId,
            EventName = certificate.Event != null ? certificate.Event.Name : null,
            EventAuxiliary = certificate.Participant?.Auxiliary,
            CertificateTemplateId = certificate.CertificateTemplateId,
            TemplateName = certificate.CertificateTemplate != null ? certificate.CertificateTemplate.Name : null,
            CertificateType = certificate.CertificateType,
            Status = certificate.Status,
            GeneratedAt = certificate.GeneratedAt,
            IssuedAt = certificate.IssuedAt,
            FilePath = certificate.FilePath,
            RevocationReason = certificate.RevocationReason,
            RevokedBy = certificate.RevokedBy,
            RevokedAt = certificate.RevokedAt
        };
    }

    private static bool IsValidTransition(CertificateStatus current, CertificateStatus next) =>
        current == next || (current, next) switch
        {
            (CertificateStatus.Draft, CertificateStatus.Generated) => true,
            (CertificateStatus.Generated, CertificateStatus.Issued) => true,
            (CertificateStatus.Generated, CertificateStatus.Revoked) => true,
            (CertificateStatus.Issued, CertificateStatus.Revoked) => true,
            _ => false
        };

    public async Task<CertificateDto?> GetByCertificateNumberAsync(string certificateNumber, CancellationToken token = default)
    {
        var certificate = await _certificateRepository.GetByCertificateNumberAsync(certificateNumber, token);
        if (certificate == null)
        {
            return null;
        }

        return new CertificateDto
        {
            Id = certificate.Id,
            CertificateNumber = certificate.CertificateNumber,
            ParticipantId = certificate.ParticipantId,
            ParticipantName = certificate.Participant != null ? certificate.Participant.FullName : null,
            ParticipantMembershipId = certificate.Participant != null ? certificate.Participant.MembershipId : null,
            ParticipantJamaat = certificate.Participant?.Jamaat,
            ParticipantDila = certificate.Participant?.Dila,
            ParticipantIlaqa = certificate.Participant?.Ilaqa,
            ParticipantAuxiliary = certificate.Participant?.Auxiliary,
            EventId = certificate.EventId,
            EventName = certificate.Event != null ? certificate.Event.Name : null,
            EventAuxiliary = certificate.Participant?.Auxiliary,
            CertificateTemplateId = certificate.CertificateTemplateId,
            TemplateName = certificate.CertificateTemplate != null ? certificate.CertificateTemplate.Name : null,
            CertificateType = certificate.CertificateType,
            Status = certificate.Status,
            GeneratedAt = certificate.GeneratedAt,
            IssuedAt = certificate.IssuedAt,
            FilePath = certificate.FilePath,
            RevocationReason = certificate.RevocationReason,
            RevokedBy = certificate.RevokedBy,
            RevokedAt = certificate.RevokedAt
        };
    }

    public async Task<IReadOnlyCollection<CertificateDto>> GetAllAsync(CancellationToken token = default)
    {
        var certificates = await _certificateRepository.GetAllAsync(token);
        var resultList = new List<CertificateDto>();

        foreach (var certificate in certificates)
        {
            resultList.Add(new CertificateDto
            {
                Id = certificate.Id,
                CertificateNumber = certificate.CertificateNumber,
                ParticipantId = certificate.ParticipantId,
                ParticipantName = certificate.Participant != null ? certificate.Participant.FullName : null,
                ParticipantMembershipId = certificate.Participant != null ? certificate.Participant.MembershipId : null,
                ParticipantJamaat = certificate.Participant?.Jamaat,
                ParticipantDila = certificate.Participant?.Dila,
                ParticipantIlaqa = certificate.Participant?.Ilaqa,
                ParticipantAuxiliary = certificate.Participant?.Auxiliary,
                EventId = certificate.EventId,
                EventName = certificate.Event != null ? certificate.Event.Name : null,
                EventAuxiliary = certificate.Participant?.Auxiliary,
                CertificateTemplateId = certificate.CertificateTemplateId,
                TemplateName = certificate.CertificateTemplate != null ? certificate.CertificateTemplate.Name : null,
                CertificateType = certificate.CertificateType,
                Status = certificate.Status,
                GeneratedAt = certificate.GeneratedAt,
                IssuedAt = certificate.IssuedAt,
                FilePath = certificate.FilePath,
                RevocationReason = certificate.RevocationReason,
                RevokedBy = certificate.RevokedBy,
                RevokedAt = certificate.RevokedAt
            });
        }

        return resultList;
    }

    public async Task<IReadOnlyCollection<CertificateDto>> GetByEventIdAsync(Guid eventId, CancellationToken token = default)
    {
        var certificates = await _certificateRepository.GetByEventIdAsync(eventId, token);
        var resultList = new List<CertificateDto>();

        foreach (var certificate in certificates)
        {
            resultList.Add(new CertificateDto
            {
                Id = certificate.Id,
                CertificateNumber = certificate.CertificateNumber,
                ParticipantId = certificate.ParticipantId,
                ParticipantName = certificate.Participant != null ? certificate.Participant.FullName : null,
                ParticipantMembershipId = certificate.Participant != null ? certificate.Participant.MembershipId : null,
                ParticipantJamaat = certificate.Participant?.Jamaat,
                ParticipantDila = certificate.Participant?.Dila,
                ParticipantIlaqa = certificate.Participant?.Ilaqa,
                ParticipantAuxiliary = certificate.Participant?.Auxiliary,
                EventId = certificate.EventId,
                EventName = certificate.Event != null ? certificate.Event.Name : null,
                EventAuxiliary = certificate.Participant?.Auxiliary,
                CertificateTemplateId = certificate.CertificateTemplateId,
                TemplateName = certificate.CertificateTemplate != null ? certificate.CertificateTemplate.Name : null,
                CertificateType = certificate.CertificateType,
                Status = certificate.Status,
                GeneratedAt = certificate.GeneratedAt,
                IssuedAt = certificate.IssuedAt,
                FilePath = certificate.FilePath,
                RevocationReason = certificate.RevocationReason,
                RevokedBy = certificate.RevokedBy,
                RevokedAt = certificate.RevokedAt
            });
        }

        return resultList;
    }

    public async Task<CertificateDto> CreateAsync(CreateCertificateDto dto, string? createdBy, CancellationToken token = default)
    {
        var participantCertificates = await _certificateRepository.GetByParticipantIdAsync(dto.ParticipantId, token);
        if (participantCertificates.Any(x => x.EventId == dto.EventId && x.Status != CertificateStatus.Revoked))
        {
            throw new InvalidOperationException("This participant already has an active certificate for this event.");
        }

        var certificateNumber = string.IsNullOrWhiteSpace(dto.CertificateNumber)
            ? $"JCS-{DateTime.UtcNow:yyyy}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}"
            : dto.CertificateNumber;

        var certificate = new Certificate
        {
            Id = Guid.NewGuid(),
            CertificateNumber = certificateNumber,
            ParticipantId = dto.ParticipantId,
            EventId = dto.EventId,
            CertificateTemplateId = dto.CertificateTemplateId,
            CertificateType = dto.CertificateType,
            Status = CertificateStatus.Generated,
            GeneratedAt = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        await _certificateRepository.AddAsync(certificate, token);

        return new CertificateDto
        {
            Id = certificate.Id,
            CertificateNumber = certificate.CertificateNumber,
            ParticipantId = certificate.ParticipantId,
            EventId = certificate.EventId,
            EventAuxiliary = certificate.Participant?.Auxiliary,
            CertificateTemplateId = certificate.CertificateTemplateId,
            CertificateType = certificate.CertificateType,
            Status = certificate.Status,
            GeneratedAt = certificate.GeneratedAt,
            IssuedAt = certificate.IssuedAt,
            FilePath = certificate.FilePath,
            RevocationReason = certificate.RevocationReason,
            RevokedBy = certificate.RevokedBy,
            RevokedAt = certificate.RevokedAt
        };
    }

    public async Task<CertificateDto?> UpdateAsync(Guid id, UpdateCertificateDto dto, CancellationToken token = default)
    {
        var certificate = await _certificateRepository.GetByIdAsync(id, token);
        if (certificate == null)
        {
            return null;
        }

        if (!IsValidTransition(certificate.Status, dto.Status))
            throw new InvalidOperationException($"Invalid certificate status transition: {certificate.Status} to {dto.Status}.");

        certificate.Status = dto.Status;
        // Revocation updates omit FilePath; preserve the generated PDF so downloads remain available.
        if (dto.FilePath != null)
        {
            certificate.FilePath = dto.FilePath;
        }
        certificate.RevocationReason = dto.RevocationReason;
        certificate.RevokedBy = dto.RevokedBy;

        if (dto.Status == CertificateStatus.Revoked && certificate.RevokedAt == null)
        {
            certificate.RevokedAt = DateTime.UtcNow;
        }

        await _certificateRepository.UpdateAsync(certificate, token);

        return new CertificateDto
        {
            Id = certificate.Id,
            CertificateNumber = certificate.CertificateNumber,
            ParticipantId = certificate.ParticipantId,
            ParticipantName = certificate.Participant != null ? certificate.Participant.FullName : null,
            ParticipantMembershipId = certificate.Participant != null ? certificate.Participant.MembershipId : null,
            ParticipantJamaat = certificate.Participant?.Jamaat,
            ParticipantDila = certificate.Participant?.Dila,
            ParticipantIlaqa = certificate.Participant?.Ilaqa,
            ParticipantAuxiliary = certificate.Participant?.Auxiliary,
            EventId = certificate.EventId,
            EventName = certificate.Event != null ? certificate.Event.Name : null,
            EventAuxiliary = certificate.Participant?.Auxiliary,
            CertificateTemplateId = certificate.CertificateTemplateId,
            TemplateName = certificate.CertificateTemplate != null ? certificate.CertificateTemplate.Name : null,
            CertificateType = certificate.CertificateType,
            Status = certificate.Status,
            GeneratedAt = certificate.GeneratedAt,
            IssuedAt = certificate.IssuedAt,
            FilePath = certificate.FilePath,
            RevocationReason = certificate.RevocationReason,
            RevokedBy = certificate.RevokedBy,
            RevokedAt = certificate.RevokedAt
        };
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken token = default)
    {
        var certificate = await _certificateRepository.GetByIdAsync(id, token);
        if (certificate == null)
        {
            return false;
        }

        await _certificateRepository.DeleteAsync(id, token);
        return true;
    }

    public async Task<bool> RestoreAsync(Guid id, CancellationToken token = default)
    {
        await _certificateRepository.RestoreAsync(id, token);
        return true;
    }
}
