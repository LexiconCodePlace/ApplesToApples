using System;
using System.Collections.Generic;
using System.Text;

namespace ApplesToApples.Network.Messages
{
    /// <summary>
    /// Message that goes from the server to the client
    /// </summary>
    public class Message
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public MessageType Type { get; set; } = MessageType.NoAction;
    }
}
