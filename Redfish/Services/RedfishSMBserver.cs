using System;
using System.Net;
using SMBLibrary;
using SMBLibrary.Authentication.GSSAPI;
using SMBLibrary.Server;

namespace Redfish
{
    public class RedfishSMBServer : SMBServer
    {
        public RedfishSMBServer(SMBShareCollection shares, GSSProvider securityProvider)
            : base(shares, securityProvider)
        {
        }

        public void Start(IPAddress serverAddress, SMBTransportType transport, int port)
        {
            if (port < 1 || port > 65535)
            {
                throw new ArgumentOutOfRangeException(nameof(port), Localization.Localization.Current["InvalidPort"]);
            }

            // SMBLibrary implements SMB 2.0.2 / 2.1 / 3.0. SMB 2 stays enabled so older clients
            // can still negotiate down; SMB3 capable clients (Windows 8+, macOS, Linux) use 3.0.
            // The switch is stored in Settings.xml as Settings/SMB3@Enabled (default true).
            bool enableSMB3;
            try
            {
                enableSMB3 = SettingsHelper.ReadSMB3Enabled();
            }
            catch (Exception)
            {
                enableSMB3 = true;
            }

            base.Start(serverAddress, transport, port, true, true, enableSMB3, null);
        }
    }
}
