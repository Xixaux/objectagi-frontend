using System;
using System.Collections.Generic;
using System.Linq;
using FrontEndObjectAGI.Server.BusinessLogic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{

    // TODO: Fix state latching bug. Currently, 'repeat_mode' flips to true when the 
    // trigger sequence is matched, but there is no mechanism to reset it back to false 
    // on subsequent turns or when the session ends. Because it's a static flag, it 
    // remains permanently locked as true after a single use. Initial front-end testing 
    // may appear normal and functional because output fields are nulled out and the 
    // token check at index [0] masks the underlying state leak, but this relies entirely 
    // on brittle workarounds rather than a proper reset condition or scoping mechanism.


    /// <summary>
    /// Evaluates whether the current user query triggers the persistent Marco/Polo response mode.
    /// If repeat_mode is active and the user's input matches the target trigger ("Marco"), 
    /// it populates the response variables with "Polo" for the current scoring cycle. 
    /// Otherwise, it safely clears the response state so standard AI behavior resumes on subsequent turns.
    /// </summary>
    /// 

    // TODO:  Development this function: Skip function currently only identifies a skip request, it doesn't go into executing a skip. Which includes invoking a prior query likely.

    public class ActiveStateCommands
    {
        // Defines when Ai is in a "cognitive mode" that sets the context for its communication. For example, "every time I say Marco, you say Polo!"

        public static bool repeat_mode = false;
        public static string repeated_phrase = null;
        public static string FoundPairDescription = null;

        // Public variables for Skip mode
        public static bool skip_mode = false;
        public static string skipped_item = null;
        public static string skip_response_phrase = null;

        public void CommandMode_Repeat()
        {

            // (!) The sequence-scanning logic in CommandMode_Repeat() is completely generic, so changing targetSequence
            // to a different array of words will successfully trigger repeat_mode = true whenever that new sequence
            // is matched in the query.

            string[] targetSequence = { "when", "I", "say", "marco", "you", "say", "polo" };

            if (Declarations.runtime_user_query != null && Declarations.runtime_user_query.Count >= targetSequence.Length)
            {
                for (int i = 0; i <= Declarations.runtime_user_query.Count - targetSequence.Length; i++)
                {
                    var slice = Declarations.runtime_user_query.Skip(i).Take(targetSequence.Length);
                    if (slice.SequenceEqual(targetSequence, StringComparer.OrdinalIgnoreCase))
                    {
                        repeat_mode = true;
                        break;
                    }
                }
            }
        }

        public void CommandMode_Skip()
        {
            // Looks for the pattern: "can" "you" "skip" [item]
            string[] targetSequence = { "can", "you", "skip" };

            if (Declarations.runtime_user_query != null && Declarations.runtime_user_query.Count >= targetSequence.Length + 1)
            {
                for (int i = 0; i <= Declarations.runtime_user_query.Count - targetSequence.Length; i++)
                {
                    var slice = Declarations.runtime_user_query.Skip(i).Take(targetSequence.Length);
                    if (slice.SequenceEqual(targetSequence, StringComparer.OrdinalIgnoreCase))
                    {
                        // Ensure there is an item available right after the "skip" sequence
                        int itemIndex = i + targetSequence.Length;
                        if (itemIndex < Declarations.runtime_user_query.Count)
                        {
                            skip_mode = true;
                            skipped_item = Declarations.runtime_user_query[itemIndex];

                            // Construct the response phrase: "You are asking me to skip [item]"
                            skip_response_phrase = $"You are asking me to skip {skipped_item}";
                            break;
                        }
                    }
                }
            }
        }

        public void CheckRepeatResponse()
        {
            // Reset each turn so it doesn't stick around permanently
            FoundPairDescription = null;
            repeated_phrase = null;

            if (repeat_mode && Declarations.runtime_user_query != null && Declarations.runtime_user_query.Count > 0)
            {
                if (string.Equals(Declarations.runtime_user_query[0], "marco", StringComparison.OrdinalIgnoreCase))
                {
                    repeated_phrase = "polo";
                    FoundPairDescription = "polo";
                }
            }
        }

        /// <summary>
        /// Coordinates execution of all active state command checks and response builders.
        /// </summary>
        public static void RunAllCommands()
        {
            var commands = new ActiveStateCommands();

            commands.CommandMode_Repeat();
            commands.CommandMode_Skip();
            commands.CheckRepeatResponse();
        }

    }
}