/*
    For the query "the what big cow", the final runtime value of command_sequence 
    after BuildMappedSequence() is: "the what"

    Reason step by step:

    1. The input list comes from Declarations.runtime_user_query
       → ["the", "what", "big", "cow"]

    2. BuildMappedSequence() loops over each word in that list

    3. For each word:
       - Convert to lowercase + trim for lookup
       - Check if it exists as a key in InquiryWordToMeaning dictionary

    4. Matches found (case-insensitive):
       - "the"  → exists → meaning = "PAIR 2"
         → added to MappedSequence
         → appended to command_sequence as "the "

       - "what" → exists → meaning = "thing"
         → added to MappedSequence
         → appended to command_sequence as "what "

    5. No matches found:
       - "big"  → not in dictionary → completely skipped
       - "cow"  → not in dictionary → completely skipped

    6. After the loop finishes:
       - MappedSequence contains: ["PAIR 2", "thing"]
       - command_sequence contains: "the what"   (with trailing space trimmed)

    7. This is by design:
       - The method intentionally discards words that are not recognized "core" / inquiry words
       - Only dictionary-matched tokens are kept in both outputs
       - Unrecognized words (descriptors like "big", nouns like "cow", etc.) are ignored

    8. Therefore the actual runtime string value assigned to command_sequence is:
       "the what"

    9. This is exactly what gets printed in the DER report in these places:
       - Under "Command Sequence (CoreWordInterpreter.command_sequence)"
       - Under "command_sequence:" in the "WHAT YOU ACTUALLY WANTED" block

    10. If GetCoreActionDescriptors() had been called instead:
        → it would produce: "the what object object"
           (because it replaces unknown words with "object ")
        → but based on your report always showing the skipped version,
           BuildMappedSequence() is the active method being used.
*/

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public static class CoreWordInterpreter
    {
        /// <summary>
        /// Maps question/inquiry word → what it asks for / semantic meaning
        /// </summary>
        public static readonly Dictionary<string, string> InquiryWordToMeaning = new()
        {
			// the pairs are the core logic of how the interpreter turns natural language into structured data.

            { "a",         "indefinite article" },
            { "about",     "regarding / approx" },
            { "after",     "following time" },
            { "all",       "total amount" },
            { "also",      "in addition" },
            { "although",  "contrast" },
            { "am",        "current state" },
            { "an",        "indefinite article" },
            { "and",       "addition" },
            { "any",       "any one" },
            { "anything",  "select any object" },
            { "are",       "plural state" },
            { "as",        "in the manner" },
            { "at",        "specific point" },
            { "back",      "return / rear" },
            { "be",        "exist / become" },
            { "because",   "reason" },
            { "both",      "two together" },
            { "but",       "contrast" },
            { "by",        "means / agent" },
            { "can",       "ability" },
            { "come",      "move toward" },
            { "could",     "possibility" },
            { "did",       "past action" },
            { "do",        "perform action" },
            { "does",      "third person action" },
            { "doing",     "action in progress" },
            { "done",      "action completed" },
            { "either",    "one of two" },
            { "else",      "alternative case" },
            { "even",      "surprising inclusion" },
            { "every",     "each one" },
            { "everything","all things" },
            { "for",       "purpose / benefit" },
            { "forever",   "all time" },
            { "from",      "origin / source" },
            { "get",       "obtain / become" },
            { "go",        "move away" },
            { "has",       "possession" },
            { "have",      "possession" },
            { "he",        "third person male" },
            { "here",      "this place" },
            { "how",       "method" },
            { "I",         "self identity" },
            { "if",        "condition" },
            { "in",        "inside / within" },
            { "into",      "enter inside" },
            { "is",        "state of being" },
            { "it",        "neutral thing" },
            { "its",       "possessive neutral" },
            { "just",      "exactly / recently" },
            { "make",      "create" },
            { "me",        "first person object" },
            { "neither",   "not one nor other" },
            { "never",     "at no time" },
            { "none",      "zero amount" },
            { "not",       "negation" },
            { "nothing",   "absence" },
            { "of",        "belongs to" },
            { "on",        "surface / topic" },
            { "only",      "exclusion" },
            { "or",        "alternative" },
            { "other",     "different one" },
            { "otherwise", "else case" },
            { "our",       "first person plural possessive" },
            { "out",       "exterior" },
            { "over",      "above / finished" },
            { "same",      "identical" },
            { "self",      "own identity" },
            { "she",       "third person female" },
            { "should",    "recommendation" },
            { "similar",   "resemblance" },
            { "so",        "consequence" },
            { "some",      "partial amount" },
            { "something", "unspecified thing" },
            { "than",      "comparison" },
            { "that",      "distant reference" },
            { "the",       "definite article" },
            { "their",     "third person possessive" },
            { "them",      "third person plural object" },
            { "then",      "consequence" },
            { "there",     "place / existence" },
            { "these",     "plural near" },
            { "they",      "third person plural" },
            { "this",      "near reference" },
            { "though",    "contrast" },
            { "those",     "plural distant" },
            { "to",        "direction / purpose" },
            { "therefore", "result" },
            { "under",     "below / subject to" },
            { "us",        "first person plural object" },
            { "was",       "past state" },
            { "way",       "method / path" },
            { "we",        "first person plural" },
            { "what",      "thing" },
            { "when",      "event" },
            { "where",     "location" },
            { "which",     "specific choice" },
            { "while",     "during" },
            { "who",       "person / identity" },
            { "why",       "reason" },
            { "will",      "future" },
            { "with",      "accompaniment" },
            { "would",     "conditional" },
            { "you",       "second person" },
            { "your",      "second person possessive" }
        };

        // Core/variable-like words exposed as public strings (you can reference them directly)
        public static string PronounI       = "I";
        public static string PronounYou     = "you";
        public static string PronounWe      = "we";
        public static string PronounThey    = "they";
        public static string This           = "this";
        public static string That           = "that";
        public static string It             = "it";
        public static string AuxiliaryBe    = "be";
        public static string AuxiliaryHave  = "have";
        public static string AuxiliaryDo    = "do";
        public static string ModalCan       = "can";
        public static string ModalWill      = "will";
        public static string NegationNot    = "not";
        public static string ConditionalIf  = "if";
        public static string ConjunctionAnd = "and";
        public static string ConjunctionOr  = "or";
        public static string PrepOf         = "of";
        public static string PrepIn         = "in";
        public static string PrepWith       = "with";
        public static string PrepBy         = "by";
        public static string PrepFor        = "for";
        public static string PrepAbout      = "about";
        public static string VerbGo         = "go";
        public static string VerbCome       = "come";
        public static string VerbMake       = "make";

        // The sequence we will build
        public static string command_sequence = "";

        // Added: public static list for run_query_command
        public static List<string> run_query_command = new List<string>();

        /// <summary>
        /// Public list containing the mapped meaning (e.g. "reason", "PAIR 1", "PAIR 2", etc.)
        /// for each token that exists as a key in the InquiryWordToMeaning dictionary.
        /// Tokens are processed in original order; words not found in the dictionary are skipped.
        /// </summary>
        public static List<string> MappedSequence { get; private set; } = new List<string>();

        /// <summary>
        /// Builds command_sequence by classifying each token
        /// </summary>
        public static void GetCoreActionDescriptors()
        {
            command_sequence = ""; // reset

            var tokens = Declarations.runtime_user_query ?? new List<string>();

            if (tokens == null || !tokens.Any())
                return;

            var keysLower = InquiryWordToMeaning.Keys
                .Select(k => k.ToLowerInvariant())
                .ToHashSet(); // fast lookup, case-insensitive

            foreach (var word in tokens)
            {
                string cleaned = word.Trim().ToLowerInvariant();

                if (keysLower.Contains(cleaned))
                {
                    command_sequence += word + " ";
                }
                else
                {
                    command_sequence += "object ";
                }
            }

            command_sequence = command_sequence.TrimEnd();
        }

        /// <summary>
        /// Populates MappedSequence with the corresponding dictionary values for each word
        /// that matches a key (case-insensitive lookup).
        ///
        /// Also rebuilds command_sequence (for backward compatibility) using only the matched words.
        /// Words not present in the dictionary are ignored in both outputs.
        /// </summary>
        public static void BuildMappedSequence()
        {
            MappedSequence.Clear();
            command_sequence = string.Empty;

            var tokens = Declarations.runtime_user_query ?? new List<string>();

            if (tokens == null || tokens.Count == 0)
            {
                return;
            }

            // Fast lookup for core words
            var coreLookup = InquiryWordToMeaning
                .ToDictionary(
                    kv => kv.Key.ToLowerInvariant(),
                    kv => kv.Value,
                    StringComparer.OrdinalIgnoreCase);

            // Collect non-core words for numbering (we'll assign numbers as we encounter them)
            var nonCoreLookup = Declarations.runtime_query_noncore_words != null
                ? new HashSet<string>(Declarations.runtime_query_noncore_words, StringComparer.OrdinalIgnoreCase)
                : new HashSet<string>();

            int objectCounter = 1;

            // Single pass: decide for each original token
            foreach (var word in tokens)
            {
                string cleaned = word.Trim().ToLowerInvariant();

                if (coreLookup.TryGetValue(cleaned, out var meaning))
                {
                    // Core word: keep original form + add meaning to MappedSequence
                    MappedSequence.Add(meaning);
                    command_sequence += word + " ";
                }
                else if (nonCoreLookup.Contains(cleaned))
                {
                    // Non-core word: replace with numbered placeholder
                    command_sequence += $"object_word_{objectCounter} ";
                    objectCounter++;
                    // Optionally: still add something to MappedSequence if you want, e.g.
                    // MappedSequence.Add($"object_word_{objectCounter - 1}");
                }
                // else: truly unknown → skip (as before)
            }

            command_sequence = command_sequence.TrimEnd();

            // Added logic: if the list items sequence is "word object 73", "word object 91" and "word object 47" then add "I have you" to run_query_command
            if (MappedSequence.Count == 3 &&
                MappedSequence[0] == "word object 73" &&
                MappedSequence[1] == "word object 91" &&
                MappedSequence[2] == "word object 47")
            {
                run_query_command.Add("I have you");
            }
        }

        // Helpers
        public static IEnumerable<string> GetAllInquiryWords() => InquiryWordToMeaning.Keys;
        public static IEnumerable<string> GetAllMeanings()     => InquiryWordToMeaning.Values;
    }
}