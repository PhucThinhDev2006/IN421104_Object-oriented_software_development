using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>Cài đặt IMemberRepository lưu trữ trong bộ nhớ.</summary>
public class InMemoryMemberRepository : IMemberRepository
{
    private readonly List<Member> _members = new();

    /// <inheritdoc />
    public void Add(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);
        _members.Add(member);
    }

    /// <inheritdoc />
    public IReadOnlyList<Member> GetByClub(Guid clubId)
        => _members.Where(m => m.ClubId == clubId).ToList().AsReadOnly();
}
