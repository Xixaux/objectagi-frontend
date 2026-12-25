using System;
using System.Collections.Generic;
using System.Linq;


// Natural Language Processing (NLP) parser designed to categorize specific words within a query. It essentially acts as a "keyword tagger" that identifies words based on pre-defined dictionaries (lists of descriptors).

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public record ElementOccurrence(
        string Word,           // Original casing as it appears in the sentence
        int SentencePosition,  // Zero-based index in the sentence's word array
        int GlobalPosition,    // Zero-based index in the whole query (concatenated words)
        string ElementCategoryMatches        // Name of the matching list (e.g., "Height_Descriptor")
    );

    public class QueryParsing_Elements
    {
        // Flat list of all found element words (original casing), in document order
        public List<string> found_element_items = new List<string>();

        // Grouped by sentence: each inner list contains ElementOccurrence objects
        // (one per found element in that sentence, with position and list info)
        public List<List<ElementOccurrence>> found_elements_by_sentence = new List<List<ElementOccurrence>>();

        public void GeneralElements()
        {
            found_element_items.Clear();
            found_elements_by_sentence.Clear();

            if (QueryParsing_SentenceStructure.query_sentence_set == null ||
                !QueryParsing_SentenceStructure.query_sentence_set.Any())
            {
                Declarations.ProcessOutput.Add("DEBUG: No sentences available in query_sentence_set");
                return;
            }

            // Prepare all lists to check against
            var allLists = new List<(string Name, List<string> Items)>
            {
                ("Math_Value_Descriptor", Declarations.Math_Value_Descriptor),
                ("just_word_object", Declarations.just_word_object),
                ("Measurement_Action_list", Declarations.Measurement_Action_list),
                ("Measurement_Scale_list", Declarations.Measurement_Scale_list),
                ("Meta_Creator_list", Declarations.Meta_Creator_list),
                ("Moral_Descriptor", Declarations.Moral_Descriptor),
                ("Mortality_Status", Declarations.Mortality_Status),
                ("Motion_Delivery_Descriptor", Declarations.Motion_Delivery_Descriptor),
                ("use_object_list", Declarations.use_object_list),
                ("Motion_Descriptor", Declarations.Motion_Descriptor),
                ("Movement_Descriptor", Declarations.Movement_Descriptor),
                ("Movement_Relativity_Descriptor", Declarations.Movement_Relativity_Descriptor),
                ("Containment_Descriptor", Declarations.Containment_Descriptor),
                ("family_relationship_objects", Declarations.family_relationship_objects),
                ("Object_Arrangement_Action_list", Declarations.Object_Arrangement_Action_list),
                ("Object_Entry_Status_list", Declarations.Object_Entry_Status_list),
                ("Intelligence_Descriptor", Declarations.Intelligence_Descriptor),
                ("Purpose_Descriptor", Declarations.Purpose_Descriptor),
                ("Spritual_Meta_Descriptor", Declarations.Spritual_Meta_Descriptor),
                ("Object_Modification_Descriptor", Declarations.Object_Modification_Descriptor),
                ("Information_Request_Descriptor", Declarations.Information_Request_Descriptor),
                ("Object_Retrieval_Descriptor", Declarations.Object_Retrieval_Descriptor),
                ("Object_Sensation_Descriptor", Declarations.Object_Sensation_Descriptor),
                ("Occurence_Descriptor", Declarations.Occurence_Descriptor),
                ("order_word_list", Declarations.order_word_list),
                ("Connectivity_Descriptor", Declarations.Connectivity_Descriptor),
                ("Hierarchy_Descriptor", Declarations.Hierarchy_Descriptor),
                ("Person_Reference_Descriptor", Declarations.Person_Reference_Descriptor),
                ("PhysicalStatus", Declarations.PhysicalStatus),
                ("radius_object_list", Declarations.radius_object_list),
                ("Reality_Descriptor", Declarations.Reality_Descriptor),
                ("decision_objects", Declarations.decision_objects),
                ("Relative_Position", Declarations.Relative_Position),
                ("Replicate_Descriptor", Declarations.Replicate_Descriptor),
                ("Requirement_Descriptor", Declarations.Requirement_Descriptor),
                ("Rotation_Descriptor", Declarations.Rotation_Descriptor),
                ("Scale_Descriptor", Declarations.Scale_Descriptor),
                ("Selection_Descriptor", Declarations.Selection_Descriptor),
                ("Sequence_Descriptor", Declarations.Sequence_Descriptor),
                ("Shape_Descriptor", Declarations.Shape_Descriptor),
                ("Similarity_Descriptor", Declarations.Similarity_Descriptor),
                ("Start_Descriptor", Declarations.Start_Descriptor),
                ("Cognitive_Descriptor", Declarations.Cognitive_Descriptor),
                ("Access_Descriptor", Declarations.Access_Descriptor),
                ("Sort_Descriptor", Declarations.Sort_Descriptor),
                ("Speed_Descriptor", Declarations.Speed_Descriptor),
                ("Control_Descriptor", Declarations.Control_Descriptor),
                ("Structural_Descriptor", Declarations.Structural_Descriptor),
                ("Time_Descriptor", Declarations.Time_Descriptor),
                ("Time_Frequency_Descriptor", Declarations.Time_Frequency_Descriptor),
                ("Time_Tense_list", Declarations.Time_Tense_list),
                ("BelongsToCategory_list", Declarations.BelongsToCategory_list),
                ("attraction_words", Declarations.attraction_words),
                ("list_of_colors", Declarations.list_of_colors),
                ("consciousness_objects", Declarations.consciousness_objects),
                ("countries_list", Declarations.countries_list),
                ("Worth_Value_Descriptor", Declarations.Worth_Value_Descriptor),
                ("Weight_Descriptor", Declarations.Weight_Descriptor),
                ("Direction_Descriptor", Declarations.Direction_Descriptor),
                ("Permission_Consent_Descriptor", Declarations.Permission_Consent_Descriptor),
                ("Emotion_Descriptor", Declarations.Emotion_Descriptor),
                ("True_False_Descriptor", Declarations.True_False_Descriptor),
                ("Gender_Descriptor", Declarations.Gender_Descriptor),
                ("Species_Descriptor", Declarations.Species_Descriptor),
                ("memory_objects", Declarations.memory_objects),
                ("metaphysical_objects", Declarations.metaphysical_objects),
                ("Width_Descriptor", Declarations.Width_Descriptor),
                ("Mature_Descriptor", Declarations.Mature_Descriptor),
                ("selection_objects", Declarations.selection_objects),
                ("Metaphysical_Descriptor", Declarations.Metaphysical_Descriptor),
                ("number_object_list", Declarations.number_object_list),
                ("Text_Descriptor", Declarations.Text_Descriptor),
                ("Size_Descriptor", Declarations.Size_Descriptor),
                ("Accuracy_Descriptor", Declarations.Accuracy_Descriptor),
                ("ActionCause_list", Declarations.ActionCause_list),
                ("ActionEffect_list", Declarations.ActionEffect_list),
                ("ActionEvent_list", Declarations.ActionEvent_list),
                ("ActionMethod_list", Declarations.ActionMethod_list),
                ("ActionPurpose_list", Declarations.ActionPurpose_list),
                ("Action_Descriptor", Declarations.Action_Descriptor),
                ("Active_Status_list", Declarations.Active_Status_list),
                ("Age_Descriptor", Declarations.Age_Descriptor),
                ("Angle_Descriptor", Declarations.Angle_Descriptor),
                ("Area_Position_Descriptor", Declarations.Area_Position_Descriptor),
                ("Arrival_Descriptor", Declarations.Arrival_Descriptor),
                ("Arrival_Point_Descriptor", Declarations.Arrival_Point_Descriptor),
                ("Environment_Descriptor", Declarations.Environment_Descriptor),
                ("Birther_Status_list", Declarations.Birther_Status_list),
                ("Negate_Operator_list", Declarations.Negate_Operator_list),
                ("neither_object_list", Declarations.neither_object_list),
                ("Calculation_Operation_list", Declarations.Calculation_Operation_list),
                ("Universal_Law_Descriptor", Declarations.Universal_Law_Descriptor),
                ("alphabet_objects", Declarations.alphabet_objects),
                ("Power_Descriptor", Declarations.Power_Descriptor),
                ("Comparison_Descriptor", Declarations.Comparison_Descriptor),
                ("Complexity_Descriptor", Declarations.Complexity_Descriptor),
                ("Compliance_Descriptor", Declarations.Compliance_Descriptor),
                ("Creation_Descriptor", Declarations.Creation_Descriptor),
                ("Designation_Descriptor", Declarations.Designation_Descriptor),
                ("Dimension_list", Declarations.Dimension_list),
                ("Direct_Entry_Command_list", Declarations.Direct_Entry_Command_list),
                ("Distance_Descriptor", Declarations.Distance_Descriptor),
                ("Drag_Descriptor", Declarations.Drag_Descriptor),
                ("Duration_list", Declarations.Duration_list),
                ("Equality_Descriptor", Declarations.Equality_Descriptor),
                ("Event_Descriptor", Declarations.Event_Descriptor),
                ("Existential_Descriptor", Declarations.Existential_Descriptor),
                ("Force_Descriptor", Declarations.Force_Descriptor),
                ("General_Identity_Descriptor", Declarations.General_Identity_Descriptor),
                ("Geometrical_Descriptor", Declarations.Geometrical_Descriptor),
                ("Sensory_Descriptor", Declarations.Sensory_Descriptor),
                ("Height_Descriptor", Declarations.Height_Descriptor),
                ("Identity_Descriptor", Declarations.Identity_Descriptor),
                ("InPosessionOf_list", Declarations.InPosessionOf_list),
                ("Inclusion_Status_Descriptor", Declarations.Inclusion_Status_Descriptor),
                ("Increment_Descriptor", Declarations.Increment_Descriptor),
                ("Length_Descriptor", Declarations.Length_Descriptor)
            };

            Declarations.ProcessOutput.Add("DEBUG: Element detection with positions started (per-sentence)");

            int sentenceIndex = 0;
            int globalPositionOffset = 0;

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

                var elementsInThisSentence = new List<ElementOccurrence>();

                for (int i = 0; i < words.Length; i++)
                {
                    string word = words[i];

                    // Clean for matching: remove trailing/leading punctuation
                    string cleaned = word.TrimEnd('.', ',', '!', '?', ':', ';', '"', '\'')
                                         .TrimStart('"', '\'');

                    if (string.IsNullOrWhiteSpace(cleaned))
                        continue;

                    string lower = cleaned.ToLowerInvariant();

                    foreach (var lst in allLists)
                    {
                        if (lst.Items.Contains(lower))
                        {
                            var occurrence = new ElementOccurrence(
                                Word: word,                  // keep original form including punctuation if any
                                SentencePosition: i,         // zero-based index in this sentence
                                GlobalPosition: globalPositionOffset + i,
                                ElementCategoryMatches: lst.Name
                            );

                            elementsInThisSentence.Add(occurrence);
                            found_element_items.Add(word);  // flat list gets original word

                            Declarations.ProcessOutput.Add(
                                $"DEBUG: Element found [sent {sentenceIndex}, pos {i}, global {occurrence.GlobalPosition}]: '{word}' (clean: '{cleaned}') from {lst.Name}"
                            );
                        }
                    }
                }

                if (elementsInThisSentence.Count > 0)
                {
                    found_elements_by_sentence.Add(elementsInThisSentence);
                }

                globalPositionOffset += words.Length;
            }

            Declarations.ProcessOutput.Add(
                $"DEBUG: Element detection with positions finished. " +
                $"Total elements: {found_element_items.Count}, " +
                $"Sentences with elements: {found_elements_by_sentence.Count}"
            );
        }
    }
}