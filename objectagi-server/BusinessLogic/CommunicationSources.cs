namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class CommunicationSources
    {
        public static string first_person = "I";
        public static string second_person = "you";
        public static string third_person = "he/she/it";

        /// <summary>
        /// Updates the first_person and second_person values.
        /// - first_person becomes "user admin"
        /// - second_person becomes the string representation of MessageProcessor.ActiveEHumanContactId (if available)
        /// </summary>
        public void UpdateForActiveContext()
        {
            first_person = "user admin";

            // Safely get the active contact ID as string
            // If MessageProcessor.ActiveEHumanContactId is null, it will assign null or fallback string
            second_person = EnvironmentPipeline.ActiveEHumanContactId?.ToString() 
                ?? "unknown-contact";  // or "" / null / whatever fallback you prefer
        }
    }
}