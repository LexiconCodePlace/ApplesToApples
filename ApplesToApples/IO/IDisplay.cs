using ApplesToApples.Network.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplesToApples.IO
{
    public interface IDisplay
    {
        /// <summary>
        /// Show the message to the user in some form, either in the console or in a GUI
        /// </summary>
        /// <param name="message">The server message to display</param>
        void ShowMessage(Message message);

        /// <summary>
        /// Show the message to the user in some form, either in the console or in a GUI.
        /// Note: This method is intended for displaying simple string messages, 
        /// this is in cases where the display should be simple and not 
        /// require the use of a ServerMessage object.
        /// </summary>
        /// <param name="message">The server message to display</param>
        void ShowMessage(string message);

        /// <summary>
        /// Show an error to signal the user that the action they have done is not allowed
        /// </summary>
        /// <param name="message">The message that describes what the user did wrong</param>
        void ShowError(string message);

        /// <summary>
        /// Get input from the user
        /// </summary>
        /// <param name="callback">The method to call with the user's input</param>
        /// <param name="validator">The function to validate the user's input</param>
        void GetInput(Action<string> callback, Func<string, bool> validator);

        /// <summary>
        /// Get input from the user
        /// </summary>
        /// <param name="validator">The function to validate the user's input</param>
        /// <returns>A string containing the user's input</returns>
        string GetInput(Func<string, bool> validator);
    }
}
