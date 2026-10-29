namespace YojanaMitra.Application.Common.Exceptions;

/// <summary>Signed in, but not allowed to do this (e.g. register a family in another village). The API turns this into 403.</summary>
public class ForbiddenException(string message) : Exception(message);
