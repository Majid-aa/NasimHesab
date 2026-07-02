namespace NasimHesab.Application.Common.Models;

public class IdentityResult
{
    public bool Succeeded { get; init; }
    public Guid UserId { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = [];

    public static IdentityResult Success(Guid userId) => new() { Succeeded = true, UserId = userId };

    public static IdentityResult Failure(IEnumerable<string> errors) =>
        new() { Succeeded = false, Errors = errors.ToList() };
}