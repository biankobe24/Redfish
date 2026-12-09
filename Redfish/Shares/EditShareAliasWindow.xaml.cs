using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Forms;
using MessageBox = System.Windows.Forms.MessageBox;
using Strings = Redfish.Localization.Localization;

namespace Redfish.Shares
{
    public partial class EditShareAliasWindow : Window
    {
        private readonly List<string> m_otherAliases;

        public EditShareAliasWindow(string sharePath, string shareAlias, List<string> otherAliases)
        {
            InitializeComponent();

            this.path_textblock.Text = sharePath;
            this.alias_textbox.Text = shareAlias ?? string.Empty;
            this.m_otherAliases = otherAliases ?? new List<string>();

            this.Loaded += EditShareAliasWindow_Loaded;
        }

        /// <summary>
        /// The alias entered by the user, valid only when the dialog returned true.
        /// </summary>
        public string ShareAlias { get; private set; }

        private void EditShareAliasWindow_Loaded(object sender, RoutedEventArgs e)
        {
            this.alias_textbox.Focus();
            this.alias_textbox.SelectAll();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            string alias = this.alias_textbox.Text.Trim();
            if (CommonUtils.IsEmptyString(alias))
            {
                MessageBox.Show(Strings.Current["ShareAliasRequired"], Strings.Current["Error"]);
                return;
            }

            if (!CommonUtils.IsValidShareName(alias))
            {
                MessageBox.Show(Strings.Current["ShareAliasInvalid"], Strings.Current["Error"]);
                return;
            }

            foreach (string otherAlias in this.m_otherAliases)
            {
                if (string.Equals(otherAlias, alias, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(Strings.Current["ShareAliasDuplicate"], Strings.Current["Error"]);
                    return;
                }
            }

            this.ShareAlias = alias;
            this.DialogResult = true;
        }
    }
}
