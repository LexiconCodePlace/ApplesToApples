using ApplesToApples.IO;
using ApplesToApples.Network.Messages;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ApplesToApples
{
    public class RemotePlayerClient
    {
        private string _ipAddress;
        private int _port;
        private IDisplay _display { get; set; }
        private IMessageSerializer _messageSerializer { get; set; }

        public RemotePlayerClient(string ipAddress, int port, IDisplay display, IMessageSerializer messageSerializer)
        {
            _ipAddress = ipAddress;
            _port = port;
            _display = display;
            _messageSerializer = messageSerializer;
        }

        public void ConnectToServer()
        {
            using TcpClient socket = new();

            socket.Connect(_ipAddress, _port);

            using NetworkStream stream = socket.GetStream();

            using BinaryWriter outToServer = new(stream, System.Text.Encoding.UTF8, leaveOpen: true);

            using BinaryReader inFromServer = new(stream, System.Text.Encoding.UTF8, leaveOpen: true);

            string nextMessage = "";

            while (!nextMessage.Contains("winner", StringComparison.OrdinalIgnoreCase))
            {
                nextMessage = inFromServer.ReadString();

                Message deserializedMessage = _messageSerializer.Deserialize(nextMessage);

                // TODO: Handle the deserialized message based on its type, use
                // different methods to handle different message types

                Console.WriteLine(nextMessage);

                if (nextMessage.Contains("Type", StringComparison.OrdinalIgnoreCase)
                    || nextMessage.Contains("keep", StringComparison.OrdinalIgnoreCase))
                {
                    string response = Console.ReadLine() ?? "";

                    outToServer.Write(response);
                    outToServer.Flush();
                }
            }
        }

        private void HandleCardSelection(Message message)
        {
            _display.ShowMessage(message);

        }
    }
}
