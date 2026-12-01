using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace ApplesToApples.Network.Connection
{
    public interface IServer
    {
        /// <summary>
        /// Set up a server and a number of connections for a number of players.
        /// The idea is to create a TCP connection of some sort and use the callback
        /// method to signal a connection of a player.
        /// </summary>
        /// <param name="port">The port for the TCP connection</param>
        /// <param name="numberOfPlayers">The number of connections that are expected</param>
        /// <param name="onPlayerConnected">A callback method to signal the connection of a player</param>
        void SetupServer(int port, int numberOfPlayers, Action<int, TcpClient> onPlayerConnected);
    }
}
