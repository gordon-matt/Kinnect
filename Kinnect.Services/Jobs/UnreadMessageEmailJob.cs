using EasyChatz;
using EasyChatz.Services;
using Hangfire;

namespace Kinnect.Services.Jobs;

[AutomaticRetry(Attempts = 0)]
public sealed class UnreadMessageEmailJob(
    IChatDeliveryQueue deliveryQueue,
    IUserInfoService userInfoService,
    IEmailService emailService,
    ILogger<UnreadMessageEmailJob> logger)
{
    private static readonly TimeSpan MinAge = TimeSpan.FromMinutes(30);

    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("Starting unread message email job.");
        }

        var cutoff = DateTime.UtcNow - MinAge;
        var pending = await deliveryQueue.ListPendingAsync(cutoff, cancellationToken);
        if (pending.Count == 0)
        {
            logger.LogInformation("No pending unread message notifications to email.");
            return;
        }

        var recipientIds = pending.Select(n => n.ToUserId).Distinct().ToList();
        var userInfo = await userInfoService.GetUserInfoAsync(recipientIds, cancellationToken);

        foreach (var group in pending.GroupBy(n => n.ToUserId))
        {
            string toUserId = group.Key;
            if (!userInfo.TryGetValue(toUserId, out var info) || string.IsNullOrWhiteSpace(info.Email))
            {
                logger.LogWarning("Skipping unread email for user {UserId}: no email address found.", toUserId);
                continue;
            }

            int count = group.Count();
            bool mentioned = group.Any(n => ChatMentions.Mentions(n.Content, toUserId));
            string subject = mentioned
                ? KinnectText.Text(KinnectServicesStrings.Email.MentionedSubject)
                : count == 1
                    ? KinnectText.Text(KinnectServicesStrings.Email.UnreadSubjectOne)
                    : KinnectText.Format(KinnectServicesStrings.Email.UnreadSubjectMany, count);

            string preview = string.Join("\r\n", group.Take(3).Select(n => "- " + ChatMentions.ToPlainText(n.Content)));
            string plural = count == 1 ? string.Empty : KinnectText.Text(KinnectServicesStrings.Email.PluralS);
            string waiting = mentioned
                ? KinnectText.Format(KinnectServicesStrings.Email.MentionedWaiting, count, plural)
                : KinnectText.Format(KinnectServicesStrings.Email.UnreadWaiting, count, plural);
            string body = KinnectText.Format(KinnectServicesStrings.Email.Body, info.Username, waiting, preview);

            try
            {
                await emailService.SendAsync(info.Email, subject, body, cancellationToken);
                await deliveryQueue.MarkDeliveredAsync(group.Select(n => n.Id).ToArray(), cancellationToken);
                logger.LogInformation(
                    "Sent unread message email to {Email} covering {Count} notification(s).",
                    info.Email, count);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send unread message email to {Email}.", info.Email);
            }
        }
    }
}