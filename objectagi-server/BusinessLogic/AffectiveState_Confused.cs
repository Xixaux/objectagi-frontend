namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class AffectiveState_Confused
    {
        public static List<string> confusion_source_object = new List<string>();
        public static int confusion_object_quantity = 0;

		public void ConfusionTrigger()
		{
			// Clear the previous state so we don't carry over words from the last query
			confusion_source_object.Clear(); 

			if (ThingRegistryLookup.not_found_in_memory_words != null && 
				ThingRegistryLookup.not_found_in_memory_words.Any())
			{
				confusion_source_object.AddRange(ThingRegistryLookup.not_found_in_memory_words);
				confusion_object_quantity = confusion_source_object.Count;
			}
		}
    }
}