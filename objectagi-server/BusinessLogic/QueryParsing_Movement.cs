using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    // Simple public record to hold each found direction descriptor + its position in the sentence
    public record DirectionOccurrence(
        string Word,           // Original casing as it appears in the sentence
        int Position,          // Zero-based index in the sentence's word array
        string CleanedWord     // Lowercased + punctuation-stripped version (for matching)
    );

    public class QueryParsing_Movement
    {
        // Public list of movement-related words (currently empty as per your request)
        public List<string> movement_word_objects = new List<string>();

        // Public list of directional descriptor words (lowercase for matching)
        public List<string> direction_descriptor_word_objects = new List<string>
        {
            "left",
            "right",
            "up",
            "down",
            "backward",
            "forward"
        };

        // Flat list of all found direction words (original casing), in document order
        public List<string> found_direction_descriptors = new List<string>();

        // Grouped by sentence: each inner list contains DirectionOccurrence objects
        // (one per found direction word in that sentence, with position info)
        public List<List<DirectionOccurrence>> found_directions_by_sentence = new List<List<DirectionOccurrence>>();

        /// <summary>
        /// Identifies occurrences of directional descriptors (left, right, up, down, etc.) 
        /// in each sentence of the query.
        /// </summary>
        public void MovementIdentifiers()
        {
            found_direction_descriptors.Clear();
            found_directions_by_sentence.Clear();

            if (QueryParsing_SentenceStructure.query_sentence_set == null ||
                !QueryParsing_SentenceStructure.query_sentence_set.Any())
            {
                Declarations.ProcessOutput.Add("DEBUG: [Movement] No sentences available in query_sentence_set");
                return;
            }

            Declarations.ProcessOutput.Add("DEBUG: Direction descriptor detection started (per-sentence)");

            int sentenceIndex = 0;

            foreach (string sentence in QueryParsing_SentenceStructure.query_sentence_set)
            {
                sentenceIndex++;

                if (string.IsNullOrWhiteSpace(sentence))
                {
                    Declarations.ProcessOutput.Add($"DEBUG: [Movement] Sentence {sentenceIndex} is empty → skipped");
                    continue;
                }

                // Split into words (same splitting logic as ReferenceFinder)
                string[] words = sentence.Split(
                    new[] { ' ', '\t', '\n', '\r' },
                    StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
                );

                if (words.Length == 0)
                {
                    Declarations.ProcessOutput.Add($"DEBUG: [Movement] Sentence {sentenceIndex} → no words after split");
                    continue;
                }

                var directionsInThisSentence = new List<DirectionOccurrence>();

                for (int i = 0; i < words.Length; i++)
                {
                    string word = words[i];

                    // Clean for matching: remove trailing/leading punctuation
                    string cleaned = word.TrimEnd('.', ',', '!', '?', ':', ';', '"', '\'')
                                         .TrimStart('"', '\'');

                    if (string.IsNullOrWhiteSpace(cleaned))
                        continue;

                    string lower = cleaned.ToLowerInvariant();

                    if (direction_descriptor_word_objects.Contains(lower))
                    {
                        var occurrence = new DirectionOccurrence(
                            Word: word,              // original form (may include punctuation)
                            Position: i,             // zero-based index in this sentence
                            CleanedWord: cleaned
                        );

                        directionsInThisSentence.Add(occurrence);
                        found_direction_descriptors.Add(word);  // flat list gets original word

                        Declarations.ProcessOutput.Add(
                            $"DEBUG: [Movement] Direction found [sent {sentenceIndex}, pos {i}]: '{word}' (clean: '{cleaned}')"
                        );
                    }
                }

                // Only add the group if we found at least one direction word in this sentence
                if (directionsInThisSentence.Count > 0)
                {
                    found_directions_by_sentence.Add(directionsInThisSentence);
                }
            }

            Declarations.ProcessOutput.Add(
                $"DEBUG: [Movement] Direction detection finished. " +
                $"Total direction descriptors: {found_direction_descriptors.Count}, " +
                $"Sentences with directions: {found_directions_by_sentence.Count}"
            );
        }
    }
}