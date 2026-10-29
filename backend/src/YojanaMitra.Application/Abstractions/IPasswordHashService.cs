using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Abstractions;

public interface IPasswordHashService
{
    string Hash(User user, string password);

    /// <summary>
    /// Checks a password. When <paramref name="user"/> is null, a dummy hash is still checked so
    /// the response takes the same time and does not reveal which mobile numbers exist.
    /// </summary>
    bool Verify(User? user, string password);
}
