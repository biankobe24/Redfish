using System.Configuration;

namespace Redfish
{
    /// <summary>
    /// Per-user interface preferences. They are kept out of the shared Settings.xml
    /// so the window never needs write access to the file that holds the service credentials.
    /// </summary>
    internal sealed class UserPreferences : ApplicationSettingsBase
    {
        internal static UserPreferences Default { get; } = new UserPreferences();

        /// <summary>
        /// The IP address last picked in the main window, stored as its string form.
        /// An empty value means "Any address".
        /// </summary>
        [UserScopedSetting]
        [DefaultSettingValue("")]
        public string ServerAddress
        {
            get { return (string)this["ServerAddress"]; }
            set { this["ServerAddress"] = value; }
        }
    }
}
