using EasyChatz.Components;
using Heroicsoft.NetForge.Abstractions.Navigation;

namespace Kinnect.Infrastructure;

public sealed class KinnectNavigation(IUserContextService userContext, IStringLocalizer localizer) : IShellNavigation
{
    public string? SearchUrlFormat => "/people?q={0}";

    public string? SearchPlaceholder => localizer[KinnectStrings.Shell.SearchPeople];

    public IReadOnlyList<ForgeNavItem>? UserMenuItems =>
    [
        new ForgeNavItem { Title = localizer[KinnectStrings.Shell.MyProfile], Href = "/me", Icon = "bi-person" },
    ];

    public Task<IReadOnlyList<ForgeNavSection>> GetSectionsAsync(CancellationToken cancellationToken = default)
    {
        bool admin = userContext.IsAdmin();
        var sections = new List<ForgeNavSection>
        {
            new()
            {
                Items =
                [
                    new ForgeNavItem { Title = localizer[KinnectStrings.Shell.Home], Href = "/", Icon = "bi-house", MatchAll = true },
                    new ForgeNavItem { Title = localizer[KinnectStrings.Shell.FamilyTree], Href = "/tree", Icon = "bi-diagram-3" },
                    new ForgeNavItem { Title = localizer[KinnectStrings.Shell.Map], Href = "/map", Icon = "bi-geo-alt" },
                    new ForgeNavItem
                    {
                        Title = localizer[KinnectStrings.Shell.Messages],
                        Href = "/messages",
                        Icon = "bi-chat",
                        BadgeComponent = typeof(ChatUnreadBadge),
                        BadgeParameters = new Dictionary<string, object>
                        {
                            ["Theme"] = "netforge",
                            ["Class"] = "nf-nav-badge",
                            // Keeps the user shown as online while they are on other pages.
                            ["TrackPresence"] = true,
                        },
                    },
                    new ForgeNavItem { Title = localizer[KinnectStrings.Shell.MyProfile], Href = "/me", Icon = "bi-person" },
                ],
            },
        };

        if (admin)
        {
            var adminItems = new List<ForgeNavItem>
            {
                new() { Title = localizer[KinnectStrings.Shell.PersonBackups], Href = "/admin/backups", Icon = "bi-archive" },
                new() { Title = localizer[KinnectStrings.Shell.Settings], Href = "/admin/settings", Icon = "bi-gear" },
                new() { Title = localizer[KinnectStrings.Shell.Logs], Href = "/logvue", Icon = "bi-journal-text" },
                new() { Title = localizer[KinnectStrings.Shell.Jobs], Href = "/hangfire", Icon = "bi-clock-history", External = true }
            };
            if (!Constants.UseKeyCloak)
            {
                adminItems.Insert(0, new ForgeNavItem { Title = localizer[KinnectStrings.Shell.Users], Href = "/admin/users", Icon = "bi-people" });
            }

            sections.Add(new ForgeNavSection { Heading = localizer[KinnectStrings.Shell.Admin], Roles = Constants.Roles.Administrator, Items = adminItems });
        }

        return Task.FromResult<IReadOnlyList<ForgeNavSection>>(sections);
    }
}
