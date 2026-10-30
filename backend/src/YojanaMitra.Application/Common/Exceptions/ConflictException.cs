namespace YojanaMitra.Application.Common.Exceptions;

/// <summary>The request clashes with the item's current state (e.g. already reviewed). The API turns this into 409.</summary>
public class ConflictException(string message) : Exception(message);
