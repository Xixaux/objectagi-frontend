using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class EnvironmentCoreFramework
    {
        // --- UNIVERSAL PROPERTIES (The "Meta" Layer) ---
        public static string Name = ""; // The identity label of any object
        public static int ID = -1;      // The numerical signature of any object

        // Public string variables to act as the keys
        public static string XObject = "X";
        public static string YObject = "Y";
        public static string ZObject = "Z";
        public static string White = "white";
        public static string Black = "black";

        // Static "List" (Dictionary) for registered objects: String Key, Integer Value
        // the integer is the object ID
        private static readonly Dictionary<string, int> _registered_objects = new Dictionary<string, int>();

        // Static lists for dimensional data
        public static List<string> twodimensional = new List<string>();
        public static List<string> threedimensional = new List<string>();

        // Static lists for shapes
        public static List<string> square = new List<string>();
        public static List<string> cube = new List<string>();
        public static List<string> circle = new List<string>();
        public static List<string> sphere = new List<string>();
        public static List<string> triangle = new List<string>();
        public static List<string> pyramid = new List<string>();

        // Declared as a static field so it is tied to the class, not an instance
        // Now referencing the variables instead of hardcoded strings
        public static (string PThing, string QThing) binary_object = (YObject, XObject);

        // End Declarations


        public void ObjectRegistration()
        {
            // Adding initial objects to the registry using the variables. 
            // Using TryAdd ensures that if they already exist, they are not changed.
            // If an object isn't registered here, it can't be used anywhere
            _registered_objects.TryAdd(XObject, 0);
            _registered_objects.TryAdd(YObject, 1);
            _registered_objects.TryAdd(ZObject, 2);
        }

        /// <summary>
        /// Adds a pair. Uses the Public Static Name and ID as the source of truth.
        /// </summary>
        public static void RegisterObject()
        {
            // Now we don't pass strings in; we use what "Presently Exists" at the top of the file
            _registered_objects.TryAdd(Name, ID);
        }

        /// <summary>
        /// Removes the pair entirely. Uses the Public Static Name as the source of truth.
        /// </summary>
        public static void UnregisterObject()
        {
            // We reference the global 'Name' to remove the object from existence
            _registered_objects.Remove(Name);
        }

        public void Binary()
        {
            // Because a Tuple (specifically a ValueTuple) is a single "container" with a fixed number of slots, you don't "add" or "remove" items like you would with a List. You simply overwrite what is inside those slots.

            // Example of accessing the renamed members
            string primary = binary_object.PThing; 
            string secondary = binary_object.QThing;

            // You can also re-assign them if needed:
            // binary_object.PThing = "Up";
            // binary_object.QThing = "Down";
        }

        public void TwoDimensional()
        {
            // RULE: Adhere to 2D requirements (X and Y)
            if (twodimensional.Contains(XObject) && twodimensional.Contains(YObject))
            {
                // This function handles dimensional logic and list processing.
            }
        }

        public void ThreeDimensional()
        {
            // RULE: Adhere to 3D requirements (X, Y, and Z)
            if (threedimensional.Contains(XObject) && 
                threedimensional.Contains(YObject) && 
                threedimensional.Contains(ZObject))
            {
                // This function handles dimensional logic and list processing.
            }
        }

        public void Shapes()
        {
            // RULE 1: Square requires 2D coordinates
            if (twodimensional.Contains(XObject) && twodimensional.Contains(YObject))
            {
                // Logic: If we have X and Y, the "Square" state is unlocked
                if (!square.Contains("ActiveSquare")) 
                {
                    square.Add("ActiveSquare");
                }
            }

            // RULE 2: Cube requires 3D coordinates
            if (threedimensional.Contains(XObject) && 
                threedimensional.Contains(YObject) && 
                threedimensional.Contains(ZObject))
            {
                // Logic: If we have X, Y, and Z, the "Cube" state is unlocked
                if (!cube.Contains("ActiveCube"))
                {
                    cube.Add("ActiveCube");
                }
            }
            
            // This function handles shape-related logic and geometry processing.
        }
    }
}