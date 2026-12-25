using System;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    /*// <summary>
    /// Handles actions and flag updates based on detected word/object sequences.
    /// Currently focuses on reacting to the greeting pattern match (foundamatch).
	/// 
		question_precursor_word_items = ['what', 'when', 'where', 'how', 'who', 'why']
		person_identification_word_items = ['you', 'your', 'we', 'our', 'me', 'he', 'she', 'I', 'their', 'they', 'them', 'us']
		append_word_items = ['and']
		selection_word_items = ['every', 'only', 'any', 'everything', 'something', 'anything', 'some', 'none', 'all', 'nothing', 'either', 'neither']
		potential_word_items = ['could', 'should', 'would']
		action_status_word_items = ['did', 'do', 'doing','can', 'will','does']
		reason_word_items = ['otherwise', 'though', 'although', 'because', 'therefore', 'but']
		logic_operator_word_items = ['if', 'else', 'or', 'then', 'so']
		negation_word_items = ['not']
		point_to_object_word_items = ['a', 'an', 'are', 'the', 'am'] 
		state_of_being_word_items = ['is', 'was', 'of', 'be', 'become']
		object_reference_word_items = ['these', 'those', 'this', 'that', 'it'] 
		location_reference_word_items = ['here', 'there']
		position_status_word_items = ['in', 'with', 'at'] 
		location_destination_word_items = ['from', 'to']
		integer_objects = ["zero", "0", "one", "1", "two", "2",  "three", "3",  "four", "4", "five",  "5", "six", "6", "seven", "7",  "eight", "8", "nine", "9"]
		calculation_operation_objects = ["plus", "minus", "add", "subtract", "equals", "sum", "multiplied by", "divided by", "negative", "positive", "odd", "even"]
	/// 
    /// </summary>*/
    public static class WordObjectSequenceActions
    {
        /// <summary>
        /// Checks if the greeting pattern was matched (Declarations.foundamatch == true).
        /// If so, sets Declarations.matchabc = true.
        /// Safe to call even if no match occurred (does nothing in that case).
        /// </summary>
        public static void SetMatchFlag()
        {
            Declarations.matchabc = Declarations.foundamatch;

            // Optional: you can add logging / debug output here if you want visibility
            // e.g. if (Declarations.matchabc) { Console.WriteLine("matchabc activated"); }
        }
    }
}