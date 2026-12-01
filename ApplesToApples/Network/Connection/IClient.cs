using System;
using System.Collections.Generic;
using System.Text;

namespace ApplesToApples.Network.Connection
{
    public interface IClient
    {
        /// <summary>
        /// Setup the connection and connect the client to the server
        /// </summary>
        void SetupClient();
    }
}
