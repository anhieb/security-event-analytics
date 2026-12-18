using SecurityEventAnalytics.Api.Models;

namespace SecurityEventAnalytics.Api.Repositories;

public interface ISecurityEventRepository
{
    IEnumerable<SecurityEvent> GetAll();
    SecurityEvent? GetSingle(Guid id);
    SecurityEvent Add(SecurityEvent entity);
    void Delete(Guid id);
}
