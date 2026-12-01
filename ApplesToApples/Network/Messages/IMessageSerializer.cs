using System;
using System.Collections.Generic;
using System.Text;

namespace ApplesToApples.Network.Messages
{
    public interface IMessageSerializer
    {
        /// <summary>
        /// Serialize the message converting it to a string
        /// </summary>
        /// <param name="message"> The message to serialize</param>
        /// <returns></returns>
        string SerializeMessage(Message message);

        /// <summary>
        /// Deserialize the message from a string to a message object
        /// </summary>
        /// <param name="message">A string conatining the serialized message</param>
        /// <returns></returns>
        Message Deserialize(string message);
    }
}
