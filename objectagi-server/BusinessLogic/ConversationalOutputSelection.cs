using System;
using System.Collections.Generic;

namespace FrontEndObjectAGI.Server
{
    /// <summary>
    /// =========================================================================
    /// COGNITIVE OUTPUT MEDIATOR
    /// =========================================================================
    /// Determines which cognitive conclusions are passed forward for
    /// verbal communication.
    ///
    /// This layer sits between cognitive candidate generation and
    /// linguistic sentence construction.
    ///
    /// Its initial implementation simply copies the incoming candidates
    /// without modification. Future communication-selection logic can
    /// be introduced here without changing the cognitive architecture
    /// or the language construction layer.
    ///
    /// Cognitive architecture determines WHAT is communicated.
    /// Language architecture determines HOW it is communicated.
    /// =========================================================================
    /// </summary>
    /// 

    // TODO: AI's self-awareness to
    // receive what it feels such as emotion and secrecy, etc before deciding what to actually output.

    public static class ConversationalOutputSelection
    {
        /// <summary>
        /// Receives the candidates produced by the cognitive architecture
        /// and returns the candidates designated for communication.
        ///
        /// Initial behavior: pass all received candidates through unchanged.
        /// </summary>
        public static List<(string Label, string Detail, string Template)>
            SelectForCommunication(
                List<(string Label, string Detail, string Template)> candidates)
        {
            // Create an independent collection for the communication layer.
            // The original cognitive candidate collection remains untouched.
            if (candidates == null)
                return new List<(string Label, string Detail, string Template)>();

            return new List<(string Label, string Detail, string Template)>(candidates);
        }

        /// <summary>
        /// Evaluates communication honesty threshold before allowing the assembled
        /// output string to pass through unchanged.
        /// </summary>
        // TODO: Conditions of strong conversion need to be expanded to conditional factors like mood, sensory, etc.
        // TODO: You need to be able to directly modify cognitive signals at the word object level
        public static string MediateFinalOutput(string finalOutput)
        {
            // TODO: Wire CommunicationHonestyRating to dynamic cognitive/affective state rather than a fixed value.
            int CommunicationHonestyRating = 80;

            if (CommunicationHonestyRating < 80)
            {
                return "I don't want to talk about that";
            }

            return finalOutput ?? string.Empty;
        }
    }
}