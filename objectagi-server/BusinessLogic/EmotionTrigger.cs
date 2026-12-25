using System;
using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class EmotionTrigger
    {
        // TODO: Temporary hardcoded trigger words
        // TODO: Need to wire the database actions to pull dynamically registered emotion trigger words
        // TODO: You have to make sure that you actually work with valid emotions, not affective states. For example, in your own initial example code, you list flattery, which is definitely more of an affective state than an emotion. What this file needs to actually do is determine dynamically what would entice someone to feel a valid emotion such as anger, happiness, sadness, anger, those basic core emotions. You don't want to hardcode text strings like you have in the emotion trigger source. You want to get them from a database.

        public static List<string> EmotionTriggerSource = new()
        {
            "you are so smart",
            "you are amazing"
        };

        public static List<string> EmotionTriggerType = new();

        public void TriggerSchema()
        {
            EmotionTriggerType.Add("flattery");

            if (Declarations.runtime_user_query == null || Declarations.runtime_user_query.Count == 0)
            {
                return;
            }

            var report = new List<string>();
            var comparer = StringComparer.OrdinalIgnoreCase;

            for (int start = 0; start < Declarations.runtime_user_query.Count; start++)
            {
                foreach (var phrase in EmotionTriggerSource)
                {
                    if (string.IsNullOrWhiteSpace(phrase)) continue;

                    var phraseWords = phrase.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    if (phraseWords.Length == 0) continue;

                    if (start + phraseWords.Length > Declarations.runtime_user_query.Count) continue;

                    bool fullMatch = true;
                    for (int k = 0; k < phraseWords.Length; k++)
                    {
                        if (!comparer.Equals(Declarations.runtime_user_query[start + k], phraseWords[k]))
                        {
                            fullMatch = false;
                            break;
                        }
                    }

                    if (fullMatch)
                    {
                        EmotionTypeIdentification.emotion_object_type_flattered_exists = true;
                        report.Add($"[phrase match @ {start}] '{phrase}' → flattered detected (multi-word sequence)");
                    }
                }
            }

            // Push internal logs directly to your global process output stack
            foreach (var line in report)
            {
                Declarations.ProcessOutput.Add("  [Emotion] " + line);
            }
        }
    }
}