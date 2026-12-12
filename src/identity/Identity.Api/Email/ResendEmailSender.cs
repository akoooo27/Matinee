using Identity.Api.Users;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

using Resend;

namespace Identity.Api.Email;

internal sealed class ResendEmailSender
(
    IResend resend,
    IOptions<ResendOptions> options,
    ILogger<ResendEmailSender> logger
) : IEmailSender<ApplicationUser>
{
    public Task SendConfirmationLinkAsync
    (
        ApplicationUser user,
        string email,
        string confirmationLink
    )
    {
        return SendAsync
        (
            user,
            email,
            EmailKind.ConfirmationLink,
            subject: "Confirm your email",
            html: $"<p>Confirm your account by <a href=\"{confirmationLink}\">clicking here</a>.</p>" +
                  "<p>If you didn't create an account, you can ignore this email.</p>"
        );
    }

    public Task SendPasswordResetLinkAsync(ApplicationUser user, string email, string resetLink)
    {
        return SendAsync
        (
            user,
            email,
            EmailKind.PasswordResetLink,
            subject: "Reset your password",
            html: $"<p>Reset your password by <a href=\"{resetLink}\">clicking here</a>.</p>" +
                  "<p>If you didn't request a password reset, you can ignore this email.</p>"
        );
    }

    public Task SendPasswordResetCodeAsync
    (
        ApplicationUser user,
        string email,
        string resetCode
    )
    {
        return SendAsync
        (
            user,
            email,
            EmailKind.PasswordResetCode,
            subject: "Reset your password",
            html: $"<p>Reset your password with this code: <strong>{resetCode}</strong></p>" +
                  "<p>If you didn't request a password reset, you can ignore this email.</p>"
        );
    }

    private async Task SendAsync
    (
        ApplicationUser user,
        string email,
        EmailKind kind,
        string subject,
        string html
    )
    {
        EmailMessage message = new()
        {
            From = options.Value.From,
            To = email,
            Subject = subject,
            HtmlBody = html
        };

        ResendResponse<Guid> response;

        try
        {
            response = await resend.EmailSendAsync(Guid.NewGuid().ToString(), message);
        }
        catch (ResendException exception)
        {
            logger.LogError
            (
                message: "Failed to send {EmailKind} email to user {UserId}: Resend error {ResendErrorType}, HTTP status {ResendStatusCode}",
                kind,
                user.Id,
                exception.ErrorType,
                (int?)exception.StatusCode
            );

            throw;
        }

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation
            (
                message: "Sent {EmailKind} email {ResendEmailId} to user {UserId}",
                kind,
                response.Content,
                user.Id
            );
        }
    }
}
