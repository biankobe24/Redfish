/* Copyright (C) 2014-2018 Tal Aloni <tal.aloni.il@gmail.com>. All rights reserved.
 * 
 * You can redistribute this program and/or modify it under the terms of
 * the GNU Lesser Public License as published by the Free Software Foundation,
 * either version 3 of the License, or (at your option) any later version.
 */
using SMBLibrary.Server;
using SMBLibrary.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;

namespace Redfish
{
    public class ShareSettings : INotifyPropertyChanged
    {
        public List<string> ReadAccess;
        public List<string> WriteAccess;

        private string m_shareName;
        private string m_sharePath;

        /// <summary>
        /// The alias clients use to reach this folder, i.e. the last segment of \\server\alias.
        /// Renaming it here changes the name the SMB server publishes.
        /// </summary>
        public string ShareName
        {
            get { return m_shareName; }
            set
            {
                if (m_shareName == value)
                {
                    return;
                }
                m_shareName = value;
                OnPropertyChanged("ShareName");
            }
        }

        public string SharePath
        {
            get { return m_sharePath; }
            set
            {
                if (m_sharePath == value)
                {
                    return;
                }
                m_sharePath = value;
                OnPropertyChanged("SharePath");
            }
        }

        /// <summary>
        /// True when the share is read-only, i.e. clients may open files for reading only
        /// and cannot modify, create or delete anything.
        /// </summary>
        public bool ReadOnly
        {
            get { return (this.WriteAccess == null || this.WriteAccess.Count == 0); }
        }

        /// <summary>
        /// Switches the share between read-only and full access (read, write and create).
        /// Full access keeps the same accounts that may read the share.
        /// </summary>
        /// <summary>
        /// 0 = read-only, 1 = full access. Bound to the drop-down of every share row.
        /// </summary>
        public int AccessModeIndex
        {
            get { return this.ReadOnly ? 0 : 1; }
            set
            {
                if (value < 0 || value > 1)
                {
                    return;
                }

                bool readOnly = (value == 0);
                if (this.ReadOnly == readOnly)
                {
                    return;
                }

                SetReadOnly(readOnly);
                OnPropertyChanged("AccessModeIndex");
            }
        }

        public void SetReadOnly(bool readOnly)
        {
            if (readOnly)
            {
                this.WriteAccess = new List<string>();
            }
            else
            {
                List<string> writeAccess = new List<string>();
                if (this.ReadAccess != null && this.ReadAccess.Count > 0)
                {
                    writeAccess.AddRange(this.ReadAccess);
                }
                else
                {
                    writeAccess.Add("*");
                }
                this.WriteAccess = writeAccess;
            }

            OnPropertyChanged("ReadOnly");
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public ShareSettings(string shareName, string sharePath, List<string> readAccess, List<string> writeAccess)
        {
            ShareName = shareName;
            SharePath = sharePath;
            ReadAccess = readAccess;
            WriteAccess = writeAccess;
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = this.PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public FileSystemShare InitializeShare()
        {
            string shareName = this.ShareName;
            string sharePath = this.SharePath;
            List<string> readAccess = this.ReadAccess;
            List<string> writeAccess = this.WriteAccess;
            FileSystemShare share = new FileSystemShare(shareName, new NTDirectoryFileSystem(sharePath));
            share.AccessRequested += delegate (object sender, AccessRequestArgs args)
            {
                bool hasReadAccess = Contains(readAccess, "Users") || Contains(readAccess, args.UserName);
                bool hasWriteAccess = Contains(writeAccess, "Users") || Contains(writeAccess, args.UserName);
                if (args.RequestedAccess == FileAccess.Read)
                {
                    args.Allow = hasReadAccess;
                }
                else if (args.RequestedAccess == FileAccess.Write)
                {
                    args.Allow = hasWriteAccess;
                }
                else // FileAccess.ReadWrite
                {
                    args.Allow = hasReadAccess && hasWriteAccess;
                }
            };
            return share;
        }

        private bool Contains(List<string> list, string value)
        {
            return (IndexOf(list, value) >= 0);
        }

        private int IndexOf(List<string> list, string value)
        {
            for (int index = 0; index < list.Count; index++)
            {
                if (string.Equals(list[index], value, StringComparison.OrdinalIgnoreCase))
                {
                    return index;
                }
            }
            return -1;
        }
    }
}
