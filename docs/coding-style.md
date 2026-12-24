# Matinee C# coding style

## 1. Purpose

This guide defines the canonical style for all handwritten C# in Matinee, including production code, tests and Aspire hosts.

Follow the [root EditorConfig](../.editorconfig) and any directory-specific overrides.
Use this guide for decisions that formatters and analyzers cannot make, especially argument layout and naming.

The examples illustrate conventions. Apply guidance about specific layers, frameworks and test fixtures only where
they are used. The examples do not require adding projects, packages or helpers.

Matinee's conventions take precedence over generic recommendations where they differ.

### 1.1. Priorities

Apply the following priorities when making coding-style decisions.

1. Preserve correctness and observable behavior.
2. Preserve architectural boundaries and public contracts.
3. Follow this guide.
4. Respect the solution's language, framework and analyzer constraints.
5. Favor clear, maintainable and predictable code.
6. Apply Microsoft conventions where Matinee has no established preference.

### 1.2. Scope

Preserve the following during style changes.

- Public APIs and interface implementations.
- Accessibility and nullability.
- Dependency injection behavior and service lifetimes.
- Execution and initialization order.
- Exception handling.
- Cancellation behavior.
- Query execution and EF Core translation.
- HTTP routing, model binding and serialization.
- Test discovery and test intent.
- Meaningful comments and documentation.

Keep architectural changes, behavioral improvements and performance optimizations separate from restyling work.

Exclude generated migrations, designer files and generated source from manual restyling.

## 2. Whitespace and indentation

### 2.1. Indentation

Use four spaces for each C# indentation level.

Use spaces instead of tabs.

Indent continuation lines by one additional indentation level relative to their containing expression.

```csharp
public async Task<User?> FindAsync(
    Guid userId,
    CancellationToken cancellationToken)
{
    return await dbContext.Users
        .Where(user => user.Id == userId)
        .SingleOrDefaultAsync(cancellationToken);
}
```

Avoid vertical alignment that depends on the length of an identifier or declaration.

### 2.2. Line length

Target a maximum line length of 120 characters.

Allow occasional lines approaching 140 characters where wrapping would reduce readability.

Longer lines can improve readability in the following cases.

- Descriptive test method names.
- Regular expressions.
- Attribute declarations.
- User-facing messages.
- Long generic type names.
- URLs and documentation links.

Wrap earlier when doing so produces a clearer structure.

Keep related declarations consistent, particularly controller actions, handler signatures and fluent APIs.

### 2.3. Braces

Use Allman-style braces for types, members, accessors, control flow and statement-bodied lambdas.

```csharp
if (result.IsError)
{
    return result.Errors;
}
```

Always use braces around control-flow bodies, including single statements.

```csharp
foreach (Error error in errors)
{
    modelState.AddModelError(GetPropertyName(error), GetMessage(error));
}
```

Place `else`, `catch` and `finally` on separate lines.

```csharp
try
{
    await operation.ExecuteAsync(cancellationToken);
}
catch (InvalidOperationException exception)
{
    logger.LogError(exception, "The operation failed.");
    throw;
}
```

Compact auto-properties are permitted.

```csharp
public Guid Id { get; init; }

public required string FullName { get; set; }
```

### 2.4. Blank lines

Use a single blank line in each of these places.

- Between import groups.
- Between imports and the namespace.
- Between the namespace and the first declaration.
- Between distinct members.
- Between logical stages of a method.
- Between test sections.

Keep closely related statements together.

```csharp
ApplicationUser user = new()
{
    Id = Guid.CreateVersion7(),
    FullName = fullName,
    Email = email,
};

IdentityResult created = await userManager.CreateAsync(user, password);

if (!created.Succeeded)
{
    return UserErrors.EmailAlreadyRegistered;
}

return user.Id;
```

Remove unnecessary whitespace in the following cases.

- Multiple consecutive blank lines.
- Blank lines immediately inside an opening or closing brace.
- Blank lines between a declaration and its opening brace.
- Blank lines between an attribute and the declaration it decorates.

### 2.5. Spacing

Use standard C# spacing.

```csharp
int total = first + second;

bool accepted = value >= minimum && value <= maximum;

if (user is not null)
{
    return user;
}

Dictionary<string, object> metadata = new();

UserId id = (UserId)value;
```

Follow these spacing rules.

- One space after control-flow keywords.
- One space after commas.
- One space around binary and assignment operators.
- One space around inheritance colons.
- No padding inside parentheses or square brackets.
- No spaces around member access operators.
- No spaces between a method name and its opening parenthesis.
- No spaces inside generic angle brackets.

### 2.6. Operators across lines

Place operators at the beginning of continuation lines.

```csharp
bool canRetry = status is DeliveryStatus.Failed
    && attempts < MaximumAttempts
    && (nextAttempt is null || nextAttempt <= now);
```

```csharp
string partitionKey = httpContext.User.Identity?.Name
    ?? httpContext.Connection.RemoteIpAddress?.ToString()
    ?? "anonymous";
```

Apply the same principle to multiline conditional expressions.

```csharp
return mobile.Success
    ? $"+995{mobile.Groups["number"].Value}"
    : compact;
```

Retain parentheses where they clarify precedence.

## 3. Namespaces and imports

### 3.1. Namespaces

Use file-scoped namespaces.

```csharp
namespace Domain.Users;

public enum Role
{
    Customer,
    Admin,
    MainAdmin,
}
```

Namespaces should correspond to project and folder structure.

Preserve established namespaces when moving or restyling existing code unless a namespace change is explicitly requested.

### 3.2. Using directives

Place using directives outside and before the namespace declaration.

Organize imports by root namespace.

1. Ordinary `System` imports.
2. Other ordinary imports, grouped alphabetically by root namespace.
3. Static imports.
4. Alias imports.

Separate groups with a single blank line.

```csharp
using System.Reflection;

using NetArchTest.Rules;

using Shouldly;

using Xunit;

using TestResult = NetArchTest.Rules.TestResult;

namespace ArchitectureTests;
```

Keep related namespaces together.

```csharp
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
```

Order static and alias imports consistently where both are present.

### 3.3. Implicit and global usings

Use SDK-provided implicit usings.

Retain existing project-level global usings where they reduce repeated imports.

Keep global imports focused on dependencies used throughout the project.

Avoid introducing feature-specific global usings that obscure dependencies in unrelated files.

## 4. Naming

### 4.1. General conventions

Use descriptive English identifiers.

Prefer complete words and established abbreviations.

| Symbol | Convention | Example |
|---|---|---|
| Namespace | PascalCase | `Application.Users` |
| Class | PascalCase | `UserRegistrar` |
| Struct | PascalCase | `PhoneNumber` |
| Record | PascalCase | `RegisterUserCommand` |
| Interface | `I` + PascalCase | `IUserRegistrar` |
| Enum | PascalCase | `Role` |
| Enum member | PascalCase | `MainAdmin` |
| Generic parameter | `T` or `T` + PascalCase | `TResponse` |
| Method | PascalCase | `RegisterAsync` |
| Property | PascalCase | `FullName` |
| Event | PascalCase | `UserRegistered` |
| Local function | PascalCase | `CreateUser` |
| Method parameter | camelCase | `cancellationToken` |
| Local variable | camelCase | `roleName` |
| Local constant | camelCase | `expectedEmail` |
| Private instance field | `_camelCase` | `_domainEvents` |
| Private mutable static field | `s_camelCase` | `s_instanceCount` |
| Private static readonly field | PascalCase | `DefaultTimeout` |
| Constant field | PascalCase | `MaximumAttempts` |
| Positional record parameter | PascalCase | `FullName` |
| Class primary constructor parameter | camelCase | `userManager` |
| Test class | PascalCase + `Tests` | `PhoneNumberTests` |
| Test method | Behavioral sentence | `A_customer_can_sign_in` |

The field conventions also apply to protected implementation fields where appropriate.

Public and internal fields use PascalCase. Prefer properties when exposing state unless a field is specifically required.

### 4.2. Abbreviations

Use established C# casing for common abbreviations.

```csharp
public Guid UserId { get; init; }

public string ApiUrl { get; init; }

public string HttpMethod { get; init; }

public string JsonBody { get; init; }
```

Use these forms in new identifiers.

- `Id` over `ID`.
- `Api` over `API`.
- `Http` over `HTTP`.
- `Url` over `URL`.
- `Json` over `JSON`.

Preserve framework identifiers, existing public contracts and externally defined names.

### 4.3. Generic parameters

Use `T` for a single generic parameter whose purpose is obvious.

Use descriptive names for multiple parameters or more specialized roles.

```csharp
public interface IHandler<TMessage, TResponse>
    where TMessage : IMessage<TResponse>
{
    ValueTask<TResponse> Handle(
        TMessage message,
        CancellationToken cancellationToken);
}
```

### 4.4. Field qualification

Avoid `this.` where the field or member is unambiguous.

```csharp
private readonly IUserRegistrar _registrar;

public RegistrationService(IUserRegistrar registrar)
{
    _registrar = registrar;
}
```

Use qualification when required for disambiguation or correctness.

### 4.5. Asynchronous names

New asynchronous APIs generally use the `Async` suffix.

```csharp
Task SendAsync(
    string recipient,
    CancellationToken cancellationToken);
```

Keep the established names in the following cases.

- Mediator `Handle` methods.
- ASP.NET Core controller actions.
- Interface implementations.
- Framework callbacks.
- Behavioral test methods.
- Existing integration-test helper APIs.

Do not rename externally consumed APIs solely to satisfy this convention.

## 5. Member organization

### 5.1. Default order

Organize members in the following general sequence.

1. Constants.
2. Static fields.
3. Instance fields.
4. Constructors.
5. Properties.
6. Public operations and interface implementations.
7. Protected operations.
8. Private helpers.
9. Nested types.

Group members by responsibility within these categories.

Keep initialization-dependent fields in their required order.

Avoid mechanically sorting members when doing so would separate related behavior or change initialization semantics.

### 5.2. Accessibility

Specify accessibility explicitly for non-interface members.

```csharp
internal sealed class UserRegistrar
{
    private readonly ApplicationDbContext _dbContext;

    public UserRegistrar(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
}
```

Prefer implicit public accessibility for ordinary interface members.

```csharp
public interface IUserRegistrar
{
    Task<ErrorOr<Guid>> RegisterAsync(
        string fullName,
        string email,
        PhoneNumber phone,
        string password,
        Role role,
        CancellationToken cancellationToken);
}
```

### 5.3. Modifier order

Follow conventional C# modifier ordering.

```csharp
public sealed class UsersController
```

```csharp
internal static class IdentitySetup
```

```csharp
private static readonly TimeSpan DefaultTimeout
```

```csharp
public readonly partial struct PhoneNumber
```

```csharp
public async Task<IdentityResult> CreateAsync()
```

### 5.4. File organization

Prefer one principal type per file.

Keep nested implementation details and test-only types near the code that owns them.

Small, tightly related declarations may share a file where doing so improves readability.

Retain established file organization during formatting-only work.

## 6. Declarations and signatures

### 6.1. Short declarations

Keep short, readable declarations on one line.

```csharp
public Task<User?> FindAsync(Guid id, CancellationToken cancellationToken)
```

```csharp
private static bool IsValid(string input)
```

### 6.2. Multiline declarations

Follow these rules when a declaration wraps.

- Keep the opening parenthesis attached to the member name.
- Start the first parameter on the following line.
- Place one parameter on each line.
- Indent every parameter by four spaces.
- Attach the closing parenthesis to the last parameter.
- Keep the return type and method name together where practical.

```csharp
public async Task<ErrorOr<Guid>> RegisterAsync(
    string fullName,
    string email,
    PhoneNumber phone,
    string password,
    Role role,
    CancellationToken cancellationToken)
{
    return await CreateAsync(
        fullName: fullName,
        email: email,
        phone: phone,
        password: password,
        role: role,
        cancellationToken: cancellationToken);
}
```

Avoid splitting the method name and its opening parenthesis across lines.

Avoid partially wrapped parameter lists where the first parameter remains on the declaration line.

### 6.3. Generic declarations and constraints

Place generic constraints on separate continuation lines.

```csharp
internal sealed class ValidationBehavior<TMessage, TResponse>(
    IValidator<TMessage>? validator = null)
    : IPipelineBehavior<TMessage, TResponse>
    where TMessage : ICommand<TResponse>
    where TResponse : IErrorOr
{
    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        return await next(message, cancellationToken);
    }
}
```

Keep short individual constraint lists together.

```csharp
where TService : class, INotificationTransport
```

### 6.4. Optional parameters

Place optional parameters after required parameters as required by C#.

```csharp
private async Task<ResetLink> RequestLink(
    string email,
    ApiClient? api = null)
```

Do not add optional defaults solely to simplify existing call sites.

### 6.5. Records

Use positional records for concise immutable data contracts where suitable.

```csharp
public sealed record RegisterUserCommand(
    string FullName,
    string Email,
    string Phone,
    string Password)
    : ICommand<ErrorOr<RegisterUserResult>>;
```

Use PascalCase for positional record parameters.

Keep short records compact.

```csharp
public sealed record ConfirmEmailRequest(string Token);
```

Avoid converting existing classes into records as a formatting operation. Records introduce equality and other generated behavior.

## 7. Method calls and named arguments

Apply this convention to each call, including nested calls and framework APIs.

### 7.1. Argument-count rule

Count the arguments explicitly supplied at each invocation.

| Supplied arguments | Preferred layout |
|---|---|
| Zero | Compact invocation |
| One | Positional and inline |
| Two | Positional and inline |
| Three or more | Named, multiline, one argument per line |

The rule applies to ordinary methods and constructor invocations, including target-typed construction.

The number of supplied arguments determines the layout. Omitted optional parameters do not contribute to the count.

### 7.2. One or two arguments

Prefer compact positional calls.

```csharp
ConfirmEmailCommand command = new(userId, request.Token);

IdentityResult created = await userManager.CreateAsync(user, password);

ErrorOr<Success> result = await sender.Send(command, cancellationToken);
```

Use named arguments when they clarify otherwise ambiguous values or are required to skip optional parameters.

```csharp
CancellationToken token = new(canceled: true);

await fixture.CreateScreeningAsync(seatCount: 50);
```

One- and two-argument calls may wrap when their arguments are long or contain complex expressions.

```csharp
await queue.EnqueueAsync(
    new NotificationRequest
    {
        Recipient = recipient,
        Subject = subject,
    },
    cancellationToken);
```

### 7.3. Three or more arguments

Use explicit argument names and a vertical layout.

```csharp
ErrorOr<Guid> userId = await registrar.RegisterAsync(
    fullName: command.FullName,
    email: command.Email,
    phone: phone,
    password: command.Password,
    role: Role.Customer,
    cancellationToken: cancellationToken);
```

Apply the rule even when the argument and parameter have identical names.

```csharp
await emailSender.SendAsync(
    recipient: recipient,
    subject: subject,
    body: body,
    cancellationToken: cancellationToken);
```

Preserve parameter casing exactly.

```csharp
ReserveSeatCommand command = new(
    ScreeningId: request.ScreeningId,
    SeatId: request.SeatId,
    CustomerId: customerId);
```

```csharp
return new ReservationResult(
    Id: reservation.Id,
    ScreeningId: reservation.ScreeningId,
    SeatId: reservation.SeatId);
```

Apply the convention to framework constructors too, where valid.

```csharp
DateTimeOffset occurredAt = new(
    year: 2027,
    month: 3,
    day: 14,
    hour: 18,
    minute: 30,
    second: 0,
    offset: TimeSpan.Zero);
```

### 7.4. Argument ordering

Keep argument evaluation order unchanged.

For new calls, follow declared parameter order where practical.

Check each of the following when adding names to an existing call.

- Verify the selected overload.
- Use the actual parameter identifiers.
- Preserve casts and conversions.
- Preserve `ref`, `in` and `out` modifiers.
- Preserve evaluation order.
- Preserve optional argument behavior.
- Preserve cancellation-token propagation.
- Verify binding after the change.

Never rearrange expressions merely to match declaration order.

### 7.5. Exceptions

The named-argument rule has the following exceptions.

| Situation | Treatment |
|---|---|
| Attributes | Follow the attribute convention |
| Expanded `params` arguments | Keep elements positional |
| Collection expressions | Use collection formatting |
| Object and collection initializers | Use initializer formatting |
| Tuple elements | Preserve tuple semantics |
| Dynamic dispatch | Preserve existing binding |
| Expression trees | Change only when compiler and provider compatibility are established |
| Ambiguous overloads | Preserve the original form until equivalence is verified |
| APIs without reliable parameter metadata | Preserve valid positional syntax |

Expanded `params` calls may remain compact.

```csharp
.HaveDependencyOnAny("Infrastructure", "Web.Api", "ServiceDefaults")
```

Longer sets may be expanded.

```csharp
.HaveDependencyOnAny(
    "Domain",
    "Application",
    "Infrastructure",
    "Web.Api",
    "ServiceDefaults")
```

Do not construct an additional array simply to satisfy the named-argument rule.

### 7.6. Nested calls

Keep nested calls readable and apply the argument-count convention independently to each call.

```csharp
List<Error> errors = validationResult.Errors
    .ConvertAll(error => Error.Validation(
        code: error.ErrorCode,
        description: error.ErrorMessage,
        metadata: new Dictionary<string, object>
        {
            [ValidationErrorMetadata.PropertyName] = error.PropertyName,
        }));
```

Attach closing parentheses to the final argument or initializer.

Avoid placing individual closing parentheses on separate lines without a readability reason.

## 8. Constructors and dependency injection

### 8.1. Primary constructors

Prefer primary constructors for straightforward dependency injection where their storage and capture behavior are appropriate.

```csharp
internal sealed class CurrentUserReader(
    IHttpContextAccessor httpContextAccessor,
    UserManager<ApplicationUser> userManager)
    : ICurrentUserReader
{
    public async Task<ApplicationUser?> FindAsync()
    {
        ClaimsPrincipal? principal = httpContextAccessor.HttpContext?.User;

        if (principal is null)
        {
            return null;
        }

        return await userManager.GetUserAsync(principal);
    }
}
```

Keep short single-dependency constructors on one line when readable.

```csharp
public sealed class UsersController(ISender sender) : ApiController
```

Use camelCase for class primary constructor parameters.

### 8.2. Traditional constructors

Use traditional constructors when explicit field ownership, validation, initialization or multiple constructors improve clarity.

```csharp
internal sealed class EmailService
{
    private readonly IEmailSender _sender;
    private readonly EmailOptions _options;

    public EmailService(
        IEmailSender sender,
        IOptions<EmailOptions> options)
    {
        _sender = sender;
        _options = options.Value;
    }
}
```

Use readonly fields for dependencies that do not change after construction.

### 8.3. Base constructors

Place wrapped base-constructor calls beneath the constructor declaration.

```csharp
public NotificationSender(
    IOptions<NotificationOptions> options,
    INotificationTransport transport)
    : base(
        options.Value.SenderAddress,
        options.Value.SenderName)
{
    _transport = transport;
}
```

Apply the named-argument convention to base-constructor calls containing three or more eligible arguments.

### 8.4. Constructor conversions

Converting between primary and traditional constructors requires explicit semantic review.

A conversion must preserve all of the following.

- Field storage.
- Generated captures.
- Readonly semantics.
- Initialization order.
- Base-constructor execution.
- Dependency validation.
- Constructor accessibility.

Do not perform this conversion as routine restyling.

### 8.5. Dependency registration

Group registration by responsibility.

Keep independent registrations on separate lines.

```csharp
services.AddScoped<IUserRegistrar, UserRegistrar>();
services.AddScoped<IConfirmationLinkSender, ConfirmationLinkSender>();
services.AddScoped<IEmailConfirmer, EmailConfirmer>();
```

Use a fluent chain for configuration of the same service or builder.

```csharp
services
    .AddIdentity<ApplicationUser, IdentityRole<Guid>>(ConfigureAccounts)
    .AddDefaultTokenProviders()
    .AddEntityFrameworkStores<ApplicationDbContext>();
```

Keep options delegates readable.

```csharp
services.AddMediator(options =>
{
    options.ServiceLifetime = ServiceLifetime.Scoped;
    options.PipelineBehaviors = [typeof(ValidationBehavior<,>)];
});
```

Retain registration order and service lifetimes during formatting work.

## 9. Types and modern C# syntax

### 9.1. Explicit local types

Prefer explicit types for local declarations.

```csharp
PhoneNumber phone = PhoneNumber.From(command.Phone);

IdentityResult created = await userManager.CreateAsync(user, password);

ErrorOr<Guid> userId = await registrar.RegisterAsync(
    fullName: command.FullName,
    email: command.Email,
    phone: phone,
    password: command.Password,
    role: Role.Customer,
    cancellationToken: cancellationToken);
```

Use `var` when the type cannot reasonably be written, particularly for anonymous types.

```csharp
var summary = new
{
    user.Id,
    user.FullName,
    user.Email,
};
```

Avoid replacing explicit interface types or nullable declarations with inference without checking their semantics.

### 9.2. Built-in type keywords

Use C# keywords.

```csharp
string email = string.Empty;
int attempts = 0;
bool succeeded = false;
object value = new();
```

Use keyword forms for static member access where applicable.

```csharp
string.IsNullOrWhiteSpace(email)
```

Preserve framework names inside contracts, documentation and reflection-dependent expressions where necessary.

### 9.3. Target-typed construction

Prefer target-typed construction where the declared type is immediately visible.

```csharp
ApplicationUser user = new()
{
    Id = Guid.CreateVersion7(),
    FullName = fullName,
};
```

```csharp
List<Error> errors = [];
```

```csharp
private readonly HashSet<string> _seatCodes = new(StringComparer.OrdinalIgnoreCase);
```

Keep the constructed type explicit when it improves comprehension inside a larger expression.

```csharp
dbContext.UserRoles.Add(new IdentityUserRole<Guid>
{
    UserId = user.Id,
    RoleId = roleId,
});
```

### 9.4. Expression-bodied members

Use expression bodies for the following members when the expression is simple.

- Computed properties.
- Forwarding methods.
- Small helpers.
- Direct mappings.
- Readable conditional expressions.

```csharp
public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

public void ClearDomainEvents() => _domainEvents.Clear();
```

When an expression body wraps, place the arrow at the beginning of its continuation line.

```csharp
private static Validation Validate(string input)
    => GeorgianMobile.IsMatch(input)
        ? Validation.Ok
        : Validation.Invalid("The phone number must be a Georgian mobile number.");
```

Use block bodies for multiple operations, significant branching, exception handling or complex workflows.

Use traditional block bodies for constructors unless an established implementation warrants preserving an existing form.

### 9.5. Pattern matching and null handling

Prefer clear pattern matching.

```csharp
if (validator is null)
{
    return await next(message, cancellationToken);
}
```

```csharp
if (user is not null)
{
    return user;
}
```

Use property patterns where they express the required condition clearly.

```csharp
catch (DbUpdateException exception)
    when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
{
    return UserErrors.EmailAlreadyRegistered;
}
```

Use null propagation and null coalescing where their behavior is equivalent and clear.

```csharp
string partitionKey = httpContext.User.Identity?.Name
    ?? httpContext.Connection.RemoteIpAddress?.ToString()
    ?? "anonymous";
```

Preserve existing null-forgiving operators during formatting-only work.

### 9.6. Conditional expressions

Use conditional expressions for straightforward value selection.

```csharp
return mobile.Success
    ? $"+995{mobile.Groups["number"].Value}"
    : compact;
```

For new code, favor guard clauses or explicit control flow when nested conditional expressions become difficult to follow.

Avoid rewriting existing control flow solely to achieve a different visual form.

### 9.7. Switch expressions

Use switch expressions for clear value mappings.

```csharp
int statusCode = error.Type switch
{
    ErrorType.Validation => StatusCodes.Status400BadRequest,
    ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
    ErrorType.Forbidden => StatusCodes.Status403Forbidden,
    ErrorType.NotFound => StatusCodes.Status404NotFound,
    ErrorType.Conflict => StatusCodes.Status409Conflict,
    _ => StatusCodes.Status500InternalServerError,
};
```

Place one arm per line and include a trailing comma.

Use a switch statement for branches that perform multiple operations where that improves readability.

### 9.8. Required and init-only members

Use `required` and `init` where they accurately describe the required construction contract.

```csharp
public required string FullName { get; init; }

public required string Email { get; init; }

public DateTimeOffset CreatedAt { get; init; }
```

Do not introduce these modifiers during ordinary restyling. They can affect construction, mutation, serialization and framework integration.

## 10. Object and collection initialization

### 10.1. Object initializers

Use multiline initializers for multiple properties.

```csharp
ApplicationUser user = new()
{
    Id = Guid.CreateVersion7(),
    FullName = fullName,
    UserName = email,
    Email = email,
    PhoneNumber = phone.Value,
};
```

Use a trailing comma after the final member.

Compact single-property initializers are acceptable when readable.

### 10.2. Nested initializers

Indent each nested initializer by one additional level.

```csharp
NotificationRequest request = new()
{
    Recipient = recipient,
    Subject = subject,
    Content = new NotificationContent
    {
        Text = message,
        Html = null,
    },
    Headers = new Dictionary<string, string>
    {
        ["X-Message-Type"] = "Account",
        ["X-Language"] = "ka",
    },
};
```

Preserve initialization order.

### 10.3. Collection expressions

Prefer collection expressions where the target type and resulting semantics are clear.

```csharp
private readonly List<IDomainEvent> _domainEvents = [];

string[] languages = ["ka", "en"];

IReadOnlyList<string> roles = [nameof(Role.Customer)];
```

Expand longer collections vertically.

```csharp
string[] frameworks =
[
    "Microsoft.EntityFrameworkCore",
    "Microsoft.AspNetCore",
    "Microsoft.Net.Http.Headers",
    "Microsoft.Extensions",
    "FluentValidation",
    "Npgsql",
];
```

Use spread elements where appropriate.

```csharp
string[] roleNames = [.. roles];
```

Retain traditional initialization when custom construction semantics matter.

```csharp
private static readonly HashSet<string> SupportedLanguages = new(StringComparer.OrdinalIgnoreCase)
{
    "ka",
    "en",
};
```

Changing the concrete collection type, comparer, mutability or allocation behavior requires separate review.

### 10.4. Dictionaries

Prefer index initializers where appropriate.

```csharp
Dictionary<string, object> metadata = new()
{
    [ValidationErrorMetadata.PropertyName] = error.PropertyName,
};
```

Keep existing `Add`-based initializers when duplicate-key behavior is significant.

### 10.5. Trailing commas

Include trailing commas when these constructs span multiple lines.

- Object initializers.
- Collection initializers.
- Dictionary initializers.
- Collection expressions.
- Array initializers.
- Enum declarations.
- Switch expression arms.

Do not add trailing commas to ordinary method parameter or argument lists.

## 11. LINQ and fluent APIs

### 11.1. Single-line expressions

Keep simple operations compact.

```csharp
bool exists = users.Any(user => user.Id == userId);
```

### 11.2. Multiline chains

Place the receiver on the first line and subsequent operations on separate continuation lines.

```csharp
Guid roleId = await dbContext.Roles
    .Where(identityRole => identityRole.Name == roleName)
    .Select(identityRole => identityRole.Id)
    .SingleAsync(cancellationToken);
```

Place the member access operator at the beginning of each continuation line.

Keep simple terminal operations attached to their own arguments.

### 11.3. Nested LINQ

Use additional indentation for nested chains.

```csharp
Dictionary<string, string[]> errorCodes = errors
    .GroupBy(GetPropertyName)
    .ToDictionary(
        group => group.Key,
        group => group
            .Select(error => error.Code)
            .ToArray());
```

### 11.4. Projections

Use multiline anonymous objects for complex projections.

```csharp
var summaries = await dbContext.Set<Customer>()
    .AsNoTracking()
    .Where(customer => customer.IsActive)
    .Select(customer => new
    {
        customer.Id,
        customer.FullName,
        ReservationCount = customer.Reservations.Count,
        Total = customer.Reservations.Sum(reservation => reservation.Total),
    })
    .OrderByDescending(customer => customer.Total)
    .ToListAsync(cancellationToken);
```

### 11.5. Entity Framework Core

Preserve expression-tree semantics.

Keep the following aspects of a query unchanged during restyling.

- Query operation order.
- Tracking choices.
- Included navigations.
- Predicate structure.
- Asynchronous terminal operations.
- Materialization boundaries.
- Cancellation behavior.
- Client-side and server-side execution boundaries.

Never introduce `AsEnumerable`, `ToList`, compiled delegates or altered materialization to simplify formatting.

### 11.6. Fluent configuration

Use a separate line for each substantive operation.

```csharp
builder.HasMany(customer => customer.Reservations)
    .WithOne(reservation => reservation.Customer)
    .HasForeignKey(reservation => reservation.CustomerId)
    .OnDelete(DeleteBehavior.Cascade);
```

### 11.7. FluentValidation

Place each validator and its configuration on separate lines.

```csharp
RuleFor(command => command.Email)
    .NotEmpty()
    .MaximumLength(UserLimits.EmailMaximumLength)
    .EmailAddress()
    .WithErrorCode(UserErrors.InvalidEmail.Code)
    .Must(BePlainAddress)
    .WithErrorCode(UserErrors.InvalidEmail.Code);
```

Group rules by validated property.

Separate independent property rules with one blank line.

Preserve the exact order of validators, conditions, cascade settings, error codes and messages.

## 12. Lambdas and delegates

### 12.1. Expression lambdas

Use expression lambdas for simple operations.

```csharp
.Where(user => user.Email == email)
```

Use descriptive parameter names where they improve comprehension.

```csharp
.Select(identityRole => identityRole.Id)
```

Use `_` for an intentionally unused parameter.

```csharp
return result.Match(_ => NoContent(), Problem);
```

### 12.2. Multiline expression lambdas

Keep the lambda arrow with its parameters.

Indent the expression on the following line.

```csharp
Record.Exception(() =>
    ((ICollection<IDomainEvent>)entity.DomainEvents).Add(new TestDomainEvent()));
```

### 12.3. Statement-bodied lambdas

Use Allman braces.

```csharp
services.AddMediator(options =>
{
    options.ServiceLifetime = ServiceLifetime.Scoped;
    options.PipelineBehaviors = [typeof(ValidationBehavior<,>)];
});
```

When the lambda is a wrapped argument, align its body with the argument.

```csharp
services.Configure<NotificationOptions>(
    "Account",
    options =>
    {
        options.TimeoutSeconds = 30;
    });
```

### 12.4. Async lambdas

Keep the async lambda declaration attached to its call where readable.

```csharp
IdentityResult assigned = await fixture.UseServiceAsync(async (UserManager<ApplicationUser> users) =>
{
    ApplicationUser user = (await users.FindByIdAsync(customer.UserId)).ShouldNotBeNull();

    user.FullName = "Nino Kapanadze";
    (await users.UpdateAsync(user)).Succeeded.ShouldBeTrue();

    return await users.AddToRoleAsync(user, nameof(Role.Admin));
});
```

### 12.5. Static lambdas

Use static lambdas where the absence of captures is intentional and improves clarity.

```csharp
.Must(static phone => phone.StartsWith('+'))
```

Keep existing captures and expression-tree compatibility intact.

Do not mechanically convert every eligible lambda into a static lambda.

### 12.6. Method groups

Use method groups when they clearly communicate the intended operation and preserve overload binding.

```csharp
return result.Match(Ok, SessionProblem);
```

Retain explicit lambdas when they communicate argument transformations or avoid ambiguity.

## 13. Asynchronous programming

### 13.1. Return types

Follow the relevant application or framework contract.

Use `Task` and `Task<T>` for ordinary asynchronous operations.

Use `ValueTask` and `ValueTask<T>` where required by an established contract or deliberately chosen implementation.

```csharp
public async ValueTask<ErrorOr<RegisterUserResult>> Handle(
    RegisterUserCommand command,
    CancellationToken cancellationToken)
```

```csharp
public async Task<ErrorOr<Guid>> RegisterAsync(
    string fullName,
    string email,
    PhoneNumber phone,
    string password,
    Role role,
    CancellationToken cancellationToken)
```

Do not interchange these return types during formatting work.

### 13.2. Cancellation

Place `CancellationToken` last in new asynchronous API parameter lists where practical.

Use `cancellationToken` as the parameter name.

Propagate cancellation through operations that support the relevant cancellation semantics.

```csharp
Guid roleId = await dbContext.Roles
    .Where(identityRole => identityRole.Name == roleName)
    .Select(identityRole => identityRole.Id)
    .SingleAsync(cancellationToken);
```

Do not introduce new cancellation behavior into existing workflows as a style change.

### 13.3. Awaited expressions

Keep short awaited calls on one line.

```csharp
IdentityResult created = await userManager.CreateAsync(user, password);
```

Wrap complex expressions at a natural boundary.

```csharp
ReservationResult reservation =
    await reservations.ReserveAsync(command, cancellationToken);
```

### 13.4. Returning tasks

Use direct forwarding where the method is intentionally a simple delegate.

```csharp
public Task<ActionResult<GetCurrentUserResult>> GetCurrentUser(CancellationToken cancellationToken)
    => ReadCurrentUser(cancellationToken);
```

Preserve existing `async`, `await`, exception and disposal behavior.

Removing `async` or `await` can affect exception timing, resource lifetime and stack traces.

### 13.5. ConfigureAwait

Use ordinary `await` in Matinee application and test code.

Do not add `ConfigureAwait(false)` mechanically.

Evaluate reusable library code independently when its execution-context requirements differ.

### 13.6. Resource disposal

Prefer using declarations where lifetime and disposal order are clear.

```csharp
using HttpRequestMessage request = new(HttpMethod.Get, route);

using HttpResponseMessage response =
    await httpClient.SendAsync(request, TestContext.Current.CancellationToken);
```

Use asynchronous disposal where the contract requires it.

```csharp
await using AsyncServiceScope scope = Services.CreateAsyncScope();
```

Do not change a resource's lifetime solely to simplify indentation.

## 14. ASP.NET Core controllers

### 14.1. Controller structure

Keep controllers focused on HTTP responsibilities.

Follow the project’s HTTP conventions for each of these responsibilities.

- Request contracts for HTTP input.
- Mediator commands and queries for application operations.
- Existing `ErrorOr` result mapping.
- Existing problem details conventions.
- Explicit response metadata.

Preserve established route and action names.

### 14.2. Attributes

Place one attribute per line.

Keep short attributes compact.

```csharp
[HttpPost("login")]
[EnableRateLimiting(RateLimitingPolicies.Authentication)]
```

Expand attributes containing descriptions or complex arguments.

```csharp
[ProducesResponseType<ProblemDetails>(
    StatusCodes.Status409Conflict,
    ProblemJson,
    Description = "The email is already registered.")]
```

Preserve the distinction between constructor arguments and named attribute properties.

The ordinary named-argument threshold does not apply to attribute declarations.

### 14.3. Action methods

Use consistent vertical declarations for multi-parameter controller actions.

```csharp
public async Task<ActionResult> Login(
    LoginRequest request,
    CancellationToken cancellationToken)
{
    LoginCommand command = new(
        Email: request.Email,
        Password: request.Password,
        RememberMe: request.RememberMe);

    ErrorOr<Success> result = await sender.Send(command, cancellationToken);

    return result.Match(_ => NoContent(), Problem);
}
```

Separate these stages with a blank line.

1. Request mapping.
2. Dispatch.
3. Response mapping.

Preserve action parameters even when they appear unused if they participate in the HTTP contract or model binding.

## 15. Clean Architecture conventions

### 15.1. SharedKernel

Keep foundational types independent of outer application projects.

Use simple abstractions, explicit collection exposure and predictable member organization.

### 15.2. Domain

Keep domain business rules, value objects, limits, roles and errors within the domain layer.

Use existing domain conventions for validation and normalization.

```csharp
public static Error InvalidEmail { get; } = Error.Validation(
    code: "Users.InvalidEmail",
    description: "Enter a valid email address.");
```

Preserve Vogen member signatures and generated-code integration.

### 15.3. Application

Keep each command or query with its handler, result and validator.

Use feature-specific interfaces for external operations.

Use guard clauses for expected failures.

```csharp
if (userId.IsError)
{
    return userId.Errors;
}
```

Keep infrastructure-specific technologies out of Application.

### 15.4. Infrastructure

Keep persistence, Identity, email delivery and external service implementations in Infrastructure.

Group dependency registration by responsibility.

Preserve EF Core mapping order, Identity configuration, exception translation and database behavior.

### 15.5. Web.Api

Keep transport-specific concerns in the API project.

Preserve middleware ordering, authentication, authorization, rate limiting, localization and HTTP contracts.

### 15.6. Aspire

Follow the same general C# style in AppHost and ServiceDefaults.

Use readable fluent chains for resource configuration.

Retain resource dependencies, startup ordering and existing configuration callbacks.

## 16. Testing conventions

### 16.1. Test names

Use descriptive, underscore-separated behavioral sentences.

```csharp
[Fact]
public void An_entity_keeps_every_domain_event_in_the_order_they_were_registered()
```

```csharp
[Fact]
public async Task A_deleted_account_cannot_be_retrieved_with_its_previous_cookie()
```

A test name should communicate the behavior, relevant scenario and expected outcome.

Use the `Tests` suffix for test classes.

Avoid renaming existing tests during formatting-only work.

### 16.2. Arrange, Act, Assert

Use explicit section comments.

```csharp
[Fact]
public void An_entity_has_no_domain_events_left_after_they_are_cleared()
{
    // Arrange
    TestEntity entity = CreateEntityWith(new TestDomainEvent());

    // Act
    entity.ClearDomainEvents();

    // Assert
    entity.DomainEvents.ShouldBeEmpty();
}
```

Separate sections with a single blank line.

Omit genuinely empty sections.

```csharp
[Theory]
[InlineData("555123456")]
[InlineData("+995555123456")]
public void A_Georgian_mobile_number_is_normalized(string input)
{
    // Act
    PhoneNumber phone = PhoneNumber.From(input);

    // Assert
    phone.Value.ShouldBe("+995555123456");
}
```

Treat setup assertions as part of Arrange when they establish required preconditions.

### 16.3. Parameterized tests

Use one `[InlineData]` attribute per line.

```csharp
[Theory]
[InlineData(null, "საჭიროა ავთენტიფიკაცია")]
[InlineData("ka", "საჭიროა ავთენტიფიკაცია")]
[InlineData("en", "Unauthorized")]
public async Task A_visitor_without_a_session_is_asked_to_sign_in(
    string? language,
    string message)
{
    // Act
    ApiResponse response = await _api.GetCurrentUser(language);

    // Assert
    response.ShouldRequireSignIn(message);
}
```

Preserve meaningful Unicode text and exact test inputs.

### 16.4. Assertions

Use Shouldly consistently.

Keep straightforward assertions compact.

```csharp
response.Status.ShouldBe(HttpStatusCode.OK);
response.NoStore.ShouldBeTrue();
```

Expand complex assertion chains.

```csharp
user["roles"]!
    .AsArray()
    .Select(role => role!.GetValue<string>())
    .ShouldBe(
        ["Customer", "Admin"],
        ignoreOrder: true);
```

Keep related assertions together.

Separate distinct subjects or assertion groups with one blank line.

Preserve assertion ordering and the exact behavior being verified.

### 16.5. Test data

Use explicit local types and target-typed construction.

```csharp
TestDomainEvent first = new();
TestDomainEvent second = new();
TestEntity entity = CreateEntityWith(first);
```

Use collection expressions where the intended type is clear.

```csharp
entity.DomainEvents.ShouldBe([first, second]);
```

Use named arguments for three or more eligible arguments, including test-data construction.

### 16.6. Helpers and nested types

Place private helpers after the test methods.

Place nested test classes, records and supporting types at the end of the test class.

Keep helpers private until they have a genuine shared purpose.

### 16.7. Architecture tests

Use fluent dependency assertions.

```csharp
TestResult result = domain
    .ShouldNot()
    .HaveDependencyOnAny(
        "Application",
        "Infrastructure",
        "Web.Api",
        "ServiceDefaults")
    .GetResult();

(result.FailingTypeNames ?? []).ShouldBeEmpty();
```

Preserve the existing dependency rules and assembly identities.

### 16.8. Integration tests

Reuse the test infrastructure available in the project.

- Share setup through the existing fixtures and workflow helpers where appropriate.
- Reuse the test client factory unless the test requires a separate host.
- Reuse request factories for test data.
- Keep HTTP contract verification independent of API record names.
- Preserve cancellation through `TestContext.Current.CancellationToken` where established.
- Preserve isolation between clients and scopes.
- Retain asynchronous setup, cleanup and disposal.

Keep workflow stages visually separated.

```csharp
// Arrange
CancellationToken cancellationToken = TestContext.Current.CancellationToken;
Screening screening = await fixture.CreateScreeningAsync(seatCount: 1);
await fixture.ReserveSeatAsync(screening.Id, "A1");

// Act
using HttpResponseMessage response = await client.PostAsJsonAsync(
    requestUri: $"screenings/{screening.Id}/reservations",
    value: new { Seat = "A1" },
    cancellationToken: cancellationToken);

// Assert
response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
```

## 17. Comments and documentation

Use comments to explain intent, constraints and non-obvious decisions.

Keep explanatory comments immediately above the relevant code.

```csharp
// Identity table names must be configured before foreign keys are discovered.
builder.MapIdentityTables();
```

Use standard AAA comments in tests.

Preserve existing meaningful documentation.

Omit the following from new code and formatting changes.

- Comments that merely repeat the following statement.
- Decorative separator banners.
- Generated explanatory comments.
- Commented-out implementation code.
- Unrelated documentation changes during formatting work.

Use readable Unicode text where it is meaningful to the application or its tests.

## 18. Code review checklist

Review each change for the following.

- Correct architectural placement.
- Preservation of public and framework contracts.
- Explicit types and appropriate modern syntax.
- Consistent declaration and call formatting.
- Named and multiline arguments for eligible calls with three or more arguments.
- Clear control flow and guard clauses.
- Consistent fluent chains.
- Correct async and cancellation behavior.
- Safe dependency injection and initialization.
- Preserved EF Core query semantics.
- Appropriate test organization and assertion clarity.
- Meaningful comments.
- Applicable analyzer and EditorConfig compliance.

Manually check the conventions that automation cannot enforce, especially the argument rules in section 7.
