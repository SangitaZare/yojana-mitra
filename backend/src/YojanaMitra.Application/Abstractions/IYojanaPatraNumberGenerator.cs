namespace YojanaMitra.Application.Abstractions;

public interface IYojanaPatraNumberGenerator
{
    /// <summary>Next unique family card number, e.g. "YM-26-00422" (from a database sequence).</summary>
    Task<string> NextAsync(CancellationToken cancellationToken);
}
