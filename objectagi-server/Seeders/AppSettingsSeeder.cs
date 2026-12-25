using IntelligenceAnalytics.Data;
using IntelligenceAnalytics.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace IntelligenceAnalytics.Seeders
{
    public class AppSettingsSeeder
    {
        private readonly ApplicationDbContextAppSettings _context;

        public AppSettingsSeeder(ApplicationDbContextAppSettings context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            var definitions = new List<AppSettingsDefinition>
            {
                // ==================== 1. ACCOUNT OVERVIEW ====================
                new AppSettingsDefinition { Section = "AccountOverview", SettingKey = "AvatarUrl", Label = "Profile Avatar", ControlType = "AvatarUpload", Order = 1 },
                new AppSettingsDefinition { Section = "AccountOverview", SettingKey = "Name", Label = "Name", ControlType = "Text", IsRequired = true, Order = 2 },
                new AppSettingsDefinition { Section = "AccountOverview", SettingKey = "Username", Label = "Username", ControlType = "Text", IsRequired = true, Order = 3 },
                new AppSettingsDefinition { Section = "AccountOverview", SettingKey = "Title", Label = "Title", ControlType = "Text", Order = 4 },
                new AppSettingsDefinition { Section = "AccountOverview", SettingKey = "Company", Label = "Company", ControlType = "Text", Order = 5 },
                new AppSettingsDefinition { Section = "AccountOverview", SettingKey = "Notes", Label = "Notes", ControlType = "Textarea", Order = 6, HelperText = "Basic HTML and Emoji allowed." },
                new AppSettingsDefinition { Section = "AccountOverview", SettingKey = "Email", Label = "Email", ControlType = "Text", IsRequired = true, Order = 7 },
                new AppSettingsDefinition { Section = "AccountOverview", SettingKey = "PhoneNumber", Label = "Phone Number", ControlType = "Text", Order = 8 },
                new AppSettingsDefinition { Section = "AccountOverview", SettingKey = "Country", Label = "Country", ControlType = "Text", Order = 9 },
                new AppSettingsDefinition { Section = "AccountOverview", SettingKey = "Language", Label = "Language", ControlType = "Text", Order = 10 },
                new AppSettingsDefinition { Section = "AccountOverview", SettingKey = "PrimaryUse", Label = "Primary Use", ControlType = "Select", Order = 11,
                    Options = JsonSerializer.Serialize(new[] { "Personal Project", "Work/Company Project", "Education/Learning", "Other" }) },
                new AppSettingsDefinition { Section = "AccountOverview", SettingKey = "Industry", Label = "Industry", ControlType = "Select", Order = 12,
                    Options = JsonSerializer.Serialize(new[] { "Technology", "Finance", "Healthcare", "Manufacturing", "Education", "Other" }) },

                // ==================== 2. DATA MANAGEMENT ====================
                new AppSettingsDefinition { Section = "DataManagement", SettingKey = "Communication", Label = "Communication", ControlType = "Switch", Order = 1 },
                new AppSettingsDefinition { Section = "DataManagement", SettingKey = "Comments", Label = "Comments on items", ControlType = "Switch", Order = 2 },
                new AppSettingsDefinition { Section = "DataManagement", SettingKey = "ConnectedAppsAlert", Label = "Alert on New App Connection", ControlType = "Switch", Order = 3 },
                new AppSettingsDefinition { Section = "DataManagement", SettingKey = "AutoDeleteAfterDays", Label = "Auto Delete After", ControlType = "Select", Order = 4,
                    Options = JsonSerializer.Serialize(new[] { "Never", "30", "90", "365" }) },
                new AppSettingsDefinition { Section = "DataManagement", SettingKey = "DefaultDataVisibility", Label = "Default Data Visibility", ControlType = "Select", Order = 5,
                    Options = JsonSerializer.Serialize(new[] { "Private", "Team", "Public" }) },
                new AppSettingsDefinition { Section = "DataManagement", SettingKey = "SessionTimeoutHours", Label = "Session Timeout (Hours)", ControlType = "Number", Order = 6 },
                new AppSettingsDefinition { Section = "DataManagement", SettingKey = "DelegateUser", Label = "Delegate User", ControlType = "Text", Order = 7, HelperText = "Searchable delegate name" },

                // ==================== 3. SECURITY ====================
                new AppSettingsDefinition { Section = "Security", SettingKey = "TwoStepVerification", Label = "Two-Step Verification", ControlType = "Switch", Order = 1 },
                new AppSettingsDefinition { Section = "Security", SettingKey = "EnforcePasswordHistory", Label = "Enforce Password History", ControlType = "Switch", Order = 2 },
                new AppSettingsDefinition { Section = "Security", SettingKey = "UnusualActivityAlerts", Label = "Unusual Activity Alerts", ControlType = "Switch", Order = 3 },
                new AppSettingsDefinition { Section = "Security", SettingKey = "RequireReAuth", Label = "Require Re-authentication", ControlType = "Switch", Order = 4 },
                new AppSettingsDefinition { Section = "Security", SettingKey = "GeoRestriction", Label = "Geographic Restrictions", ControlType = "Switch", Order = 5 },
                new AppSettingsDefinition { Section = "Security", SettingKey = "LogoutOnIPChange", Label = "Logout on IP Change", ControlType = "Switch", Order = 6 },
                new AppSettingsDefinition { Section = "Security", SettingKey = "BlockPublicApi", Label = "Block Public API Access", ControlType = "Switch", Order = 7 },
                new AppSettingsDefinition { Section = "Security", SettingKey = "AutoLockScreen", Label = "Auto Lock Screen", ControlType = "Switch", Order = 8 },
                new AppSettingsDefinition { Section = "Security", SettingKey = "DataEncryption", Label = "Data Encryption (AES-256)", ControlType = "Switch", Order = 9 },
                new AppSettingsDefinition { Section = "Security", SettingKey = "SsoOnly", Label = "SSO Only Mode", ControlType = "Switch", Order = 10 },
                new AppSettingsDefinition { Section = "Security", SettingKey = "Passwordless", Label = "Passwordless Login", ControlType = "Switch", Order = 11 },
                new AppSettingsDefinition { Section = "Security", SettingKey = "LeakMonitoring", Label = "Data Leak Monitoring", ControlType = "Switch", Order = 12 },
                // AI Specifics
                new AppSettingsDefinition { Section = "Security", SettingKey = "RemoveEhumansSocial", Label = "Remove eHumans Who Initiate Social Problems", ControlType = "Switch", Order = 13 },
                new AppSettingsDefinition { Section = "Security", SettingKey = "BlockAngerAccess", Label = "Block Elevated Anger Access", ControlType = "Switch", Order = 14 },
                
                new AppSettingsDefinition { Section = "Security", SettingKey = "MaxFailedAttempts", Label = "Max Failed Attempts", ControlType = "Number", Order = 15 },
                new AppSettingsDefinition { Section = "Security", SettingKey = "PasswordExpiry", Label = "Password Expiry (Days)", ControlType = "Number", Order = 16 },
                new AppSettingsDefinition { Section = "Security", SettingKey = "AuditRetention", Label = "Audit Log Retention", ControlType = "Select", Order = 17,
                    Options = JsonSerializer.Serialize(new[] { "30", "90", "365", "infinity" }) },
                new AppSettingsDefinition { Section = "Security", SettingKey = "SecurityEmail", Label = "Security Alert Email", ControlType = "Text", Order = 18 },

                // ==================== 4. PRIVACY = : "Privacy", SettingKey = "AgiPublic", Label = "Make AGI Environment Public", ControlType = "Switch", Order = 1 },
                new AppSettingsDefinition { Section = "Privacy", SettingKey = "EhumansPublic", Label = "Allow eHumans Public", ControlType = "Switch", Order = 2 },
                new AppSettingsDefinition { Section = "Privacy", SettingKey = "HideObjectsFeed", Label = "Hide Created Objects in Feed", ControlType = "Switch", Order = 3 },
                new AppSettingsDefinition { Section = "Privacy", SettingKey = "HideTerminatedLog", Label = "Hide Terminated Users in Log", ControlType = "Switch", Order = 4 },
                new AppSettingsDefinition { Section = "Privacy", SettingKey = "HideCreatedLog", Label = "Hide Created Users in Log", ControlType = "Switch", Order = 5 },
                // Special JSON Object Visibility
                new AppSettingsDefinition { Section = "Privacy", SettingKey = "ObjectVisibilityList", Label = "Object Visibility Settings", ControlType = "Json", Order = 6, 
                    DefaultValue = "[]", HelperText = "Stores per-object visibility and invited emails." },

                // ==================== 5. SUBSCRIPTIONS & BILLING ====================
                new AppSettingsDefinition { Section = "Subscriptions", SettingKey = "Plan", Label = "Current Plan", ControlType = "PlanSelector", Order = 1,
                    Options = JsonSerializer.Serialize(new[] { "Personal", "Team", "Enterprise" }) },
                new AppSettingsDefinition { Section = "Subscriptions", SettingKey = "CardHolder", Label = "Card Holder", ControlType = "Text", Order = 2 },
                new AppSettingsDefinition { Section = "Subscriptions", SettingKey = "CardNumber", Label = "Card Number", ControlType = "Text", Order = 3 },
                new AppSettingsDefinition { Section = "Subscriptions", SettingKey = "CardExpiration", Label = "Expiration (MM/YY)", ControlType = "Text", Order = 4 },
                new AppSettingsDefinition { Section = "Subscriptions", SettingKey = "CardCVC", Label = "CVC", ControlType = "Text", Order = 5 },
                new AppSettingsDefinition { Section = "Subscriptions", SettingKey = "BillingZip", Label = "ZIP / Postal Code", ControlType = "Text", Order = 6 }
            };

            foreach (var def in definitions)
            {
                var exists = await _context.AppSettingsDefinitions
                    .AnyAsync(d => d.Section == def.Section && d.SettingKey == def.SettingKey);

                if (!exists)
                {
                    _context.AppSettingsDefinitions.Add(def);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}