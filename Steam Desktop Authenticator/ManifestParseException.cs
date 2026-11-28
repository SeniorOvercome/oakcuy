// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Steam_Desktop_Authenticator
{
    class ManifestParseException : Exception
    {
    }

    class ManifestRecoveryException : ManifestParseException
    {
    }

    class ManifestStorageDirectoryException : ManifestParseException
    {
    }
}
