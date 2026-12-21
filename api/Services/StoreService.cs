using Microsoft.EntityFrameworkCore;
using Tilde.Api.Contracts;
using Tilde.Api.Data;
using Tilde.Api.Domain;

namespace Tilde.Api.Services;

/// <summary>Catálogo y compra de artículos con créditos (separados de XP).</summary>
public sealed class StoreService(
    TildeDbContext db,
    ICurrentUser currentUser,
    IClock clock)
{
    public async Task<IReadOnlyList<StoreItemDto>> GetStoreItemsAsync(CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var ownedIds = await db.UserStats
            .AsNoTracking()
            .Where(st => st.UserId == userId)
            .Select(st => st.OwnedStoreItemIds)
            .FirstAsync(ct);

        var items = await db.StoreItems.AsNoTracking().ToListAsync(ct);

        return items.Select(item => new StoreItemDto(
            item.Id,
            item.Name,
            item.Description,
            item.Kind.ToString(),
            item.PriceCredits.Value,
            item.Icon,
            item.Consumable,
            Owned: !item.Consumable && ownedIds.Contains(item.Id))).ToList();
    }

    public async Task<PurchaseResultDto> PurchaseStoreItemAsync(string itemId, CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var stats = await db.UserStats.FirstAsync(st => st.UserId == userId, ct);
        var item = await db.StoreItems.AsNoTracking().FirstOrDefaultAsync(i => i.Id == itemId, ct)
            ?? throw ApiException.NotFound($"Artículo desconocido: {itemId}");

        if (!item.Consumable && stats.OwnedStoreItemIds.Contains(item.Id))
            throw ApiException.Conflict("Ya tienes este artículo en tu perfil.");

        if (stats.Credits.Value < item.PriceCredits.Value)
            throw ApiException.Conflict($"Créditos insuficientes: necesitas {item.PriceCredits.Value} créditos.");

        stats.Credits -= item.PriceCredits;
        if (item.Kind == StoreItemKind.CongelarRacha)
        {
            stats.StreakFreezes += 1;
        }
        else
        {
            stats.OwnedStoreItemIds.Add(item.Id);
            db.Entry(stats).Property(x => x.OwnedStoreItemIds).IsModified = true;
        }

        db.DomainEvents.Add(new DomainEvent(
            Id: $"evt-{Guid.NewGuid():N}",
            UserId: userId,
            Type: DomainEventType.CompraTienda,
            LanguageCode: null,
            ReferenceId: item.Id,
            XpDelta: Xp.Zero,
            CreditsDelta: new Credits(-item.PriceCredits.Value),
            OccurredAt: clock.UtcNow,
            Description: $"Compra en tienda: {item.Name}"));

        await db.SaveChangesAsync(ct);

        var dto = new StoreItemDto(
            item.Id,
            item.Name,
            item.Description,
            item.Kind.ToString(),
            item.PriceCredits.Value,
            item.Icon,
            item.Consumable,
            Owned: !item.Consumable);

        return new PurchaseResultDto(dto, stats.Credits.Value, stats.StreakFreezes);
    }
}