using ApplesToApples.Cards;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ApplesToApples.Network.Messages
{
    public class SimpleMessageSerializer : IMessageSerializer
    {
        public string SerializeMessage(Message message)
        {
            var json = JsonSerializer.Serialize(message);
            byte[] bytes = Encoding.UTF8.GetBytes(json);
            return Convert.ToBase64String(bytes);
        }

        public Message Deserialize(string message)
        {
            byte[] bytes = Convert.FromBase64String(message);
            string json = Encoding.UTF8.GetString(bytes);
            return JsonSerializer.Deserialize<Message>(json) ?? new Message();
        }
    }
}