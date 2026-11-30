# backend.Api/Services/JwtService.cs

[Open actual source](../../../backend.Api/Services/JwtService.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Create a signed JWT after credential verification.

## Dependencies, types and declarations

IConfiguration provides signing inputs. Claims describe identity and role. JwtSecurityTokenHandler writes the compact token. HMAC uses the same key for signing and validation.

- Line 1. **using System.IdentityModel.Tokens.Jwt;** supplies JWT model and serialization.
- Line 2. **using System.Security.Claims;** supplies identity and role claim APIs.
- Line 3. **using System.Text;** supplies UTF-8 encoding and byte count.
- Line 4. **using Microsoft.IdentityModel.Tokens;** supplies token parameters and signing credentials.
- Line 5. **using backend.Api.Models;** supplies entities and enums.
- Line 7. **namespace backend.Api.Services;** supplies groups this file’s declarations.

## Connections and functions

- **Create** (line 11). Create a signed role-bearing JWT from the supplied User and configuration. Validate minimum key length, build claims and signing credentials, use an eight-hour lifetime, then serialize the JWT.

## Code walkthrough

### Dependencies and class state (lines 1–10)

IConfiguration provides signing inputs. Claims describe identity and role. JwtSecurityTokenHandler writes the compact token. HMAC uses the same key for signing and validation.

~~~csharp
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using backend.Api.Models;

namespace backend.Api.Services;

public class JwtService(IConfiguration cfg)
{
~~~


### Create (lines 11–30)

Create a signed role-bearing JWT from the supplied User and configuration. Validate minimum key length, build claims and signing credentials, use an eight-hour lifetime, then serialize the JWT.

~~~csharp
    public string Create(User u)
    {
        var secret = cfg["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(secret) || Encoding.UTF8.GetByteCount(secret) < 32)
            throw new InvalidOperationException("Configure Jwt:Key with a secret of at least 32 bytes.");

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()),
            new Claim(ClaimTypes.Name, u.FullName),
            new Claim(ClaimTypes.Email, u.Email),
            new Claim(ClaimTypes.Role, u.Role.ToString())
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var token = new JwtSecurityToken(cfg["Jwt:Issuer"], cfg["Jwt:Audience"], claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Does a JWT contain a password?** It carries identity claims, without the password or hash.

## Revision

IConfiguration provides signing inputs. Claims describe identity and role. JwtSecurityTokenHandler writes the compact token. HMAC uses the same key for signing and validation.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)
