using System;
using System.Collections.Generic;
using System.Text;

namespace ApplesToApples.Game
{
    public interface IGame
    {
        /// <summary>
        /// Setup and start the game
        /// </summary>
        void GameStart();

        /// <summary>
        /// End the game freeing resources and closing streams
        /// </summary>
        void GameEnd();

        /// <summary>
        /// This the method that should contain the game loop.
        /// The steps of the game that make up the game process.
        /// Normally this is the only mehod that is needed.
        /// The remaining methods are only here if the round 
        /// requires finer division of the process.
        /// </summary>
        void GameLoop();

        /// <summary>
        /// Check if the end of the game is reached in a way or another
        /// </summary>
        void CheckEndConditions();

        /// <summary>
        /// Here we do anything that should be done before 
        /// each round or at the start of a round.
        /// This is only an optional method if finer 
        /// control of the game process is needed.
        /// </summary>
        void RoundStart();

        /// <summary>
        /// Here we do what should be done in the round
        /// This is only an optional method if finer 
        /// control of the game process is needed.
        /// </summary>
        void RoundProcess();

        /// <summary>
        /// End the round and perfom any after the round actions.
        /// This is only an optional method if finer 
        /// control of the game process is needed.
        /// </summary>
        void RoundEnd();
        
    }
}
