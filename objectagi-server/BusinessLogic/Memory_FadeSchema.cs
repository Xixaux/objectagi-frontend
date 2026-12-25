namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class Memory_FadeSchema
    {

		/* 
			'as times goes by, memories fade'
			i.e.

			if (1 minute passes)
			1000 becomes 999
			if (2 minute passes)
			999 becomes 998

		 */

		// TODO: call the external perception to work with this file


		// (!) Defines recognizing topics that are brought up often

        // Public static integers to track perception and retention
        public static int external_perception_count;
        public static int memory_retention_score;

        public void FadeConfiguration()
        {
            _ = 1 + 1;

            // HARDCODED: Simulating an increase in external perception for testing
            external_perception_count += 5;

            // Execute the score calculation
            MemoryRetentionScore();
        }

        /// <summary>
        /// Updates the memory retention score based on the external perception count.
        /// Adds 1 to memory_retention_score for every 1 in external_perception_count.
        /// </summary>
        public void MemoryRetentionScore()
        {
            // Direct 1-to-1 mapping as requested
            memory_retention_score += external_perception_count;
        }
    }
}