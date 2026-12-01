using ApplesToApples.IO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplesToApples.Game
{
    public class Game : IGame
    {
        private Board _board { get; set; } = new Board();
        private IDisplay _display { get; set; } = new ConsoleDisplay();

        public Game()
        {
            // TODO : Implement game initialization logic based on the provided arguments
            List<string> startChoices = new List<string> { "1: Start Game server", "2: Join a Game", "3: Exit" };
            string message = string.Join(Environment.NewLine, startChoices);
            message = string.Join(Environment.NewLine, "Welcome to Apples to Apples!", 
                "Please choose an option to start:", message);
            _display.ShowMessage(message);
            string input = _display.GetInput(ValidateGameStartInput);

            if(input == "1")
            {
                // Start Game server
                _display.ShowMessage("Starting Game server...");
            }

            else if (input == "2")
            {
                // Join a Game
                _display.ShowMessage("Joining a Game...");
                
            }
            else if (input == "3")
            {
                // Exit
                _display.ShowMessage("Exiting the game. Goodbye!");
                Environment.Exit(0);
            }
        }

        public bool ValidateGameStartInput(string input)
        {
            bool isValid = int.TryParse(input, out int choice);
            return isValid && choice >= 1 && choice <= 3;
        }

        private void JoinGame()
        {
            _display.ShowMessage("Please enter the IP address of the server:");
            string ipAddress = _display.GetInput(ValidateIpAddress);
            _display.ShowMessage("Please enter the port of the server:");
            string port = _display.GetInput(ValidatePort);


        }

        private bool ValidateIpAddress(string ipAddress)
        {
            return !string.IsNullOrWhiteSpace(ipAddress);
        }

        private bool ValidatePort(string port)
        {
            return int.TryParse(port, out _);
        }

        public void GameStart()
        {
            throw new NotImplementedException();
        }

        public void CheckEndConditions()
        {
            throw new NotImplementedException();
        }

        public void GameEnd()
        {
            throw new NotImplementedException();
        }

        public void GameLoop()
        {
            throw new NotImplementedException();
        }

        

        public void RoundEnd()
        {
            throw new NotImplementedException();
        }

        public void RoundProcess()
        {
            throw new NotImplementedException();
        }

        public void RoundStart()
        {
            throw new NotImplementedException();
        }
    }
}
