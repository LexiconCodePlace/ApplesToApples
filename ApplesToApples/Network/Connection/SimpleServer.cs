using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ApplesToApples.Network.Connection
{
    public class SimpleServer : IServer
    {
        public void SetupServer(int port, int numberOfPlayers, Action<int, TcpClient> onPlayerConnected)
        {
            var listener = new TcpListener(IPAddress.Any, 2048);
            listener.Start();

            for (int i = 0; i < numberOfPlayers; i++)
            {
                WaitForClientConnection(listener, i, onPlayerConnected);

                //TcpClient client = new TcpClient();
                //client.Connect("localhost", port);
                //onPlayerConnected(i, client);
            }
        }

        private Task WaitForClientConnection(TcpListener listener, int playerId, Action<int, TcpClient> onPlayerConnected)
        {
            return Task.Run(() =>
            {
                TcpClient client = listener.AcceptTcpClient();
                onPlayerConnected(playerId, client);
            });
        }
    }
}
