namespace YojanaMitra.Application.Abstractions;

/// <summary>The signed-in user making this request (implemented in the API from the access token).</summary>
public interface ICurrentUser
{
    int UserId { get; }
}
