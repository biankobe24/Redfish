using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace Redfish
{
    public class CommonUtils
    {

        public static bool IsEmptyString(string value)
        {
            if (value == null)
            {
                return true;
            } 
            else if (value.Equals("")) 
            {
                return true;
            } 
            else
            {
                return false;
            }
        }

        /// <summary>
        /// A share name (alias) is the last segment of \\server\alias, so it must not contain
        /// path separators or the characters Windows rejects in file names.
        /// </summary>
        public static bool IsValidShareName(string shareName)
        {
            if (IsEmptyString(shareName))
            {
                return false;
            }

            if (shareName.Length > 80)
            {
                return false;
            }

            if (shareName.EndsWith(".") || shareName.EndsWith(" "))
            {
                return false;
            }

            char[] invalidCharacters = new char[] { '\\', '/', ':', '*', '?', '"', '<', '>', '|' };
            foreach (char invalid in invalidCharacters)
            {
                if (shareName.IndexOf(invalid) >= 0)
                {
                    return false;
                }
            }

            return true;
        }

        public static string MakeUniqueShareName(string baseName, IEnumerable<string> existingNames)
        {
            string name = baseName;
            int suffix = 2;
            while (ContainsName(existingNames, name))
            {
                name = baseName + " (" + suffix.ToString() + ")";
                suffix += 1;
            }
            return name;
        }

        private static bool ContainsName(IEnumerable<string> names, string name)
        {
            if (names == null)
            {
                return false;
            }

            foreach (string existing in names)
            {
                if (string.Equals(existing, name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
