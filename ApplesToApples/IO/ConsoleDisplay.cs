using ApplesToApples.Network.Messages;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace ApplesToApples.IO
{
    public class ConsoleDisplay : IDisplay
    {
        private string _textMessage = string.Empty;
        private Message _message = new Message();

        public void ShowMessage(Message message)
        {
            _textMessage = message.Title;
            _message = message;
            Console.WriteLine(message.Content);
            Console.WriteLine(_textMessage);
        }

        public void ShowMessage(string message)
        {
            _textMessage = message;
            Console.WriteLine(_textMessage);
        }

        public void ShowError(string message)
        {
            var previousColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {message}");
            Console.ForegroundColor = previousColor;
        }

        public void GetInput(Action<string> callback, Func<string, bool> validator)
        {
            var input = Console.ReadLine();
            input ??= string.Empty;
            if (validator(input))
            {
                callback(input);
            }
            else
            {
                ShowError("Invalid input.");
                ShowMessage(_textMessage);
                GetInput(callback, validator);
            }
        }

        public string GetInput(Func<string, bool> validator)
        {
            var input = Console.ReadLine();
            input ??= string.Empty;
            if (validator(input))
            {
                return input;
            }
            else
            {
                ShowError("Invalid input.");
                ShowMessage(_textMessage);
                return GetInput(validator);
            }
        }
    }
}
