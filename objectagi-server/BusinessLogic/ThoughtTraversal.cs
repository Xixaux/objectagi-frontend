namespace FrontEndObjectAGI.Server.BusinessLogic
{

	// TODO: define the process of thought producing an idea:
	// An idea seems to arise in the natural process of thought where something
	// *new and never perceived before" is thought of, considered potentially
	// useful, and therefore "mentally flagged" as an idea



    public class ThoughtTraversal
    {
        public class ThoughtNode
        {
            public string Thought { get; }
            public ThoughtNode Next { get; set; }

            public ThoughtNode(string thought)
            {
                Thought = thought;
                Next = null;
            }
        } 

        public ThoughtNode thought_nodes = null;

        public bool CognitiveCuriosityState { get; set; }
        public bool CognitiveAngerState { get; set; }
        public bool CognitivePlanningState { get; set; }
		public static List<string> conclusion_per_thought_traversal = new List<string>();
        public Dictionary<string, string> PerTraversalDiscovery { get; } = new Dictionary<string, string>();

        public void BuildAndTraverseThoughtNodes()
        {
            thought_nodes = null;

            if (CognitiveCuriosityState == true)
            {
                var root = new ThoughtNode("why");
                var node2 = new ThoughtNode("would");
                var node3 = new ThoughtNode("that");
                var node4 = new ThoughtNode("do");

                thought_nodes = root;
                root.Next = node2;
                node2.Next = node3;
                node3.Next = node4;
            }

            Console.WriteLine("Thought chain traversal:"); 
            ThoughtNode current = thought_nodes;
            int step = 1;

            while (current != null)
            {
                Console.WriteLine($"  Step {step}: {current.Thought}");
                current = current.Next;
                step++;
            }

            Console.WriteLine("End of thought chain.");
        }
    }
}