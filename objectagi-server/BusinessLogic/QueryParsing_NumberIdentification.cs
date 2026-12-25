using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class QueryParsing_NumberIdentification
    {
        public List<string> cardinal_number_words = new List<string>
        {
            "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten",
            "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", 
            "eighteen", "nineteen", "twenty"
        };

        public List<string> ordinal_number_words = new List<string>
        {
            "zeroth", "first", "second", "third", "fourth", "fifth", "sixth", "seventh", "eighth", 
            "ninth", "tenth", "eleventh", "twelfth", "thirteenth", "fourteenth", "fifteenth", 
            "sixteenth", "seventeenth", "eighteenth", "nineteenth", "twentieth"
        };

        public static List<(string CardinalWord, int IndexFound)> cardinal_number_words_in_query = new();
        public static List<(int ConvertedInteger, int FinalIndex)> cardinal_number_words_in_query_converted = new();

        public void IntegerContext()
        {
            cardinal_number_words_in_query.Clear();

            foreach (var word in Declarations.runtime_user_query)
            {
                string lowerWord = word?.ToLower();
                int index = cardinal_number_words.IndexOf(lowerWord);

                if (index != -1)
                {
                    cardinal_number_words_in_query.Add((word, index));
                }
            }

            // Execute the conversion after the identification is complete
            ConvertFoundWordsToIntegers();
        }

        public void ConvertFoundWordsToIntegers()
        {
            cardinal_number_words_in_query_converted.Clear();

            foreach (var item in cardinal_number_words_in_query)
            {
                // Since the list index matches the numerical value (0="zero", 1="one"),
                // we can use IndexFound as the ConvertedInteger directly.
                cardinal_number_words_in_query_converted.Add((item.IndexFound, item.IndexFound));
            }
        }
    }
}