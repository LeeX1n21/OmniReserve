using OmniReserve.Domain.Constants;
using OmniReserve.Domain.ValueObjects;

namespace OmniReserve.Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Name => $"{FirstName} {LastName}".Trim();
    public EmailAddress Email { get; private set; }
    public string PasswordHash { get; private set; }
    public string Role { get; private set; }

    public User(string firstName, string lastName, EmailAddress email, string passwordHash, string? role = null)
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PasswordHash = passwordHash;
        Role = string.IsNullOrWhiteSpace(role) ? Roles.Client : role;
    }

    public void PromoteToAdmin()
    {
        Role = Roles.Admin;
    }
}