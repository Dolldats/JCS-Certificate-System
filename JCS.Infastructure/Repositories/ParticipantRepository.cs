using JCS.Application.Interfaces.Repositories;
using JCS.Domain.Entities;
using JCS.Infastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace JCS.Infastructure.Repositories;

public sealed class ParticipantRepository : IParticipantRepository
{
    private readonly JcsDbContext _context;

    public ParticipantRepository(JcsDbContext context)
    {
        _context = context;
    }

    public async Task<Participant?> GetByIdAsync(Guid id, CancellationToken token = default)
    {
        return await _context.Participants.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, token);
    }

    public async Task<IReadOnlyCollection<Participant>> GetAllAsync(CancellationToken token = default)
    {
        return await _context.Participants.AsNoTracking().Where(x => !x.IsDeleted).ToListAsync(token);
    }

    public async Task<IReadOnlyCollection<Participant>> GetByEventIdAsync(Guid eventId, CancellationToken token = default)
    {
        return await _context.Participants.AsNoTracking()
            .Where(x => x.EventId == eventId && !x.IsDeleted)
            .ToListAsync(token);
    }

    public async Task<Participant?> GetByEventAndMembershipIdAsync(Guid eventId, string membershipId, CancellationToken token = default)
    {
        return await _context.Participants.AsNoTracking()
            .FirstOrDefaultAsync(x => x.EventId == eventId && x.MembershipId == membershipId && !x.IsDeleted, token);
    }

    public async Task AddAsync(Participant entity, CancellationToken token = default)
    {
        await _context.Participants.AddAsync(entity, token);
        await _context.SaveChangesAsync(token);
    }

    public async Task AddRangeAsync(IEnumerable<Participant> entities, CancellationToken token = default)
    {
        await _context.Participants.AddRangeAsync(entities, token);
        await _context.SaveChangesAsync(token);
    }

    public async Task UpdateAsync(Participant entity, CancellationToken token = default)
    {
        _context.Participants.Update(entity);
        await _context.SaveChangesAsync(token);
    }

    public async Task DeleteAsync(Guid id, CancellationToken token = default)
    {
        var entity = await _context.Participants.FirstOrDefaultAsync(x => x.Id == id, token);

        if (entity == null)
        {
            return;
        }

        entity.IsDeleted = true;
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = "system";
        _context.Participants.Update(entity);
        await _context.SaveChangesAsync(token);
    }

    public async Task RestoreAsync(Guid id, CancellationToken token = default)
    {
        var entity = await _context.Participants.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == id, token);
        if (entity == null) return;
        entity.IsDeleted = false;
        entity.DeletedAt = null;
        entity.DeletedBy = null;
        _context.Participants.Update(entity);
        await _context.SaveChangesAsync(token);
    }
}
