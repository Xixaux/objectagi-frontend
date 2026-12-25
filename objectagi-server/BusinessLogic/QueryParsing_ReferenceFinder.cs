using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
	// Referential words actually point to something specific (a person, object, idea, situation)

    // Simple public record to hold each found reference + its position in the sentence
    public record ReferenceOccurrence(
        string Word,           // Original casing as it appears in the sentence
        int Position,          // Zero-based index in the sentence's word array
        string CleanedWord     // Lowercased + punctuation-stripped version (for reference)
    );

    public class QueryParsing_ReferenceFinder
    {
        // Master list of reference words (lowercase for matching)
        public List<string> reference_word_objects = new List<string>
        {
            "this", "that", "them", "they", "those", "it", "he", "she"
        };

        // Flat list of all found reference words (original casing), in document order
        public List<string> found_reference_items = new List<string>();

        // Grouped by sentence: each inner list contains ReferenceOccurrence objects
        // (one per found reference in that sentence, with position info)
        public List<List<ReferenceOccurrence>> found_references_by_sentence = new List<List<ReferenceOccurrence>>();

        // Future-use mapping: will associate each reference occurrence with what it refers to
        // (e.g. "that" → "park", "it" → "the red bicycle", etc.)
        // Planned for later stages of anaphora/reference resolution
        public Dictionary<ReferenceOccurrence, string> word_object_reference_map = new Dictionary<ReferenceOccurrence, string>();

        public void IdentifyReferences()
        {
            found_reference_items.Clear();
            found_references_by_sentence.Clear();
            word_object_reference_map.Clear();

            if (QueryParsing_SentenceStructure.query_sentence_set == null ||
                !QueryParsing_SentenceStructure.query_sentence_set.Any())
            {
                Declarations.ProcessOutput.Add("DEBUG: No sentences available in query_sentence_set");
                return;
            }

            Declarations.ProcessOutput.Add("DEBUG: Reference word detection with positions started (per-sentence)");

            int sentenceIndex = 0;

            foreach (string sentence in QueryParsing_SentenceStructure.query_sentence_set)
            {
                sentenceIndex++;

                if (string.IsNullOrWhiteSpace(sentence))
                {
                    Declarations.ProcessOutput.Add($"DEBUG: Sentence {sentenceIndex} is empty → skipped");
                    continue;
                }

                // Split into words (preserving order and original spacing behavior)
                string[] words = sentence.Split(
                    new[] { ' ', '\t', '\n', '\r' },
                    StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
                );

                if (words.Length == 0)
                {
                    Declarations.ProcessOutput.Add($"DEBUG: Sentence {sentenceIndex} → no words after split");
                    continue;
                }

                var referencesInThisSentence = new List<ReferenceOccurrence>();

                for (int i = 0; i < words.Length; i++)
                {
                    string word = words[i];

                    // Clean for matching: remove trailing/leading punctuation
                    string cleaned = word.TrimEnd('.', ',', '!', '?', ':', ';', '"', '\'')
                                         .TrimStart('"', '\'');

                    if (string.IsNullOrWhiteSpace(cleaned))
                        continue;

                    string lower = cleaned.ToLowerInvariant();

                    if (reference_word_objects.Contains(lower))
                    {
                        var occurrence = new ReferenceOccurrence(
                            Word: word,              // keep original form including punctuation if any
                            Position: i,             // zero-based index in this sentence
                            CleanedWord: cleaned
                        );

                        referencesInThisSentence.Add(occurrence);
                        found_reference_items.Add(word);  // flat list gets original word

                        Declarations.ProcessOutput.Add(
                            $"DEBUG: Reference found [sent {sentenceIndex}, pos {i}]: '{word}' (clean: '{cleaned}')"
                        );
                    }
                }

                if (referencesInThisSentence.Count > 0)
                {
                    found_references_by_sentence.Add(referencesInThisSentence);
                }
            }

            Declarations.ProcessOutput.Add(
                $"DEBUG: Reference detection with positions finished. " +
                $"Total references: {found_reference_items.Count}, " +
                $"Sentences with references: {found_references_by_sentence.Count}"
            );
        }
    }
}