using System.Collections.Concurrent;
using SecurityEventAnalytics.Api.Models;

namespace SecurityEventAnalytics.Api.Repositories;

public class SecurityEventMemoryRepository : ISecurityEventRepository
{
    private readonly ConcurrentDictionary<Guid, SecurityEvent> items = new();

    public IEnumerable<SecurityEvent> GetAll() =>
        items.Values.OrderByDescending(e => e.Timestamp);

    public SecurityEvent? GetSingle(Guid id) =>
        items.TryGetValue(id, out var item) ? item : null;

    public SecurityEvent Add(SecurityEvent entity)
    {
        entity.Id = Guid.NewGuid();
        items[entity.Id] = entity;
        return entity;
    }

    public void Delete(Guid id) => items.TryRemove(id, out _);
}
