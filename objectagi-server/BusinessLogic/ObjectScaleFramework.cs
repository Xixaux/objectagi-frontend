using System;
using System.Collections.Generic;
using System.Dynamic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class ObjectScaleFramework
    {
        public void ObjectInteraction()
        {

			// The Math Engine IS NOT Dynamic:

		    // Once the DLR successfully extracts 50 and 40 and converts them to standard C# integers, the actual addition step (value1 + value2) is handled by standard CPU integer math.
			// You can handle 100% of your object's structure, routing, rules, and behavioral wiring dynamically. The only thing that isn't dynamic is the actual hardware math and raw CPU instructions at the very bottom of the execution stack.
			/* When I say "math," I am referring specifically to the fundamental arithmetic operators built into the CPU hardware:

				Addition (+)

				Subtraction (-)

				Multiplication (*)

				Division (/)

				Modulo (%)

				Bitwise operations (&, |, ^, <<, >>)
			 */

            // =========================================================================
            // STEP 1: CREATE AND SCALE THE FIRST DYNAMIC OBJECT (TARGET: 50)
            // =========================================================================

            // Instantiate object 1 via our dynamic factory helper
            // Initial state: Name = "SubAtomicParticle", ScaleLevel = 10, IsVisible = false
            dynamic particle1 = CreateDynamicParticle("SubAtomicParticle", 10, false);

            // Invoke the dynamically attached delegate 'ScaleUp' on particle1
            // Calculation: 10 * 5 = 50
            // Note: The compiler doesn't check if ScaleUp exists at build time;
            // the DLR binds and executes this at runtime.
            particle1.ScaleUp(5);


            // =========================================================================
            // STEP 2: CREATE AND SCALE THE SECOND DYNAMIC OBJECT (TARGET: 40)
            // =========================================================================

            // Instantiate object 2 independently in memory
            // Initial state: Name = "AtomicParticle", ScaleLevel = 10, IsVisible = true
            dynamic particle2 = CreateDynamicParticle("AtomicParticle", 10, true);

            // Invoke 'ScaleUp' on particle2
            // Calculation: 10 * 4 = 40
            particle2.ScaleUp(4);


            // =========================================================================
            // STEP 3: ATTACH A DYNAMIC COMBINER FUNCTION (THE METAPROGRAMMING MAGIC)
            // =========================================================================

            // We are attaching a BRAND-NEW method named 'CombineScaleLevels' directly onto particle1 at runtime.
            // 
            // Why Func<dynamic, int>?
            // - Func<T, TResult> is a standard C# delegate that RETURNS a value (unlike Action which returns void).
            // - 'dynamic' parameter: Accepts any dynamic object passed into it at runtime without requiring a shared class interface.
            // - 'int' return type: Declares that this function outputs an integer result.
            particle1.CombineScaleLevels = (Func<dynamic, int>)((dynamic targetObject) =>
            {
                // DYNAMIC LOOKUP & CASTING:
                // 1. Reads particle1.ScaleLevel dynamically (currently 50).
                // 2. Reads targetObject.ScaleLevel dynamically from whichever object was passed in (currently 40).
                // 3. Explicitly casts them to standard C# integers so the CPU can execute plain arithmetic.
                int value1 = (int)particle1.ScaleLevel;
                int value2 = (int)targetObject.ScaleLevel;

                // Simple addition (50 + 40 = 90)
                return value1 + value2;
            });


            // =========================================================================
            // STEP 4: EXECUTE THE DYNAMIC COMBINER FUNCTION
            // =========================================================================

            // Call the dynamically attached method on particle1, passing particle2 as the target argument.
            // The DLR resolves 'CombineScaleLevels', passes particle2 into the lambda, and retrieves 90.
            int combinedTotal = particle1.CombineScaleLevels(particle2);


            // =========================================================================
            // STEP 5: DICTIONARY INSPECTION & AUDITING
            // =========================================================================

            // ExpandoObject secretly implements IDictionary<string, object> under the hood.
            // By casting our dynamic objects, we can inspect all dynamic properties and methods 
            // as raw key-value pairs without using expensive Reflection (GetType().GetProperties()).
            InspectDynamicObject("Particle 1", particle1);
            InspectDynamicObject("Particle 2", particle2);

            // Final Output: 90
            Console.WriteLine($"Combined Scale Level Output: {combinedTotal}");
        }


        // =============================================================================
        // FACTORY METHOD: GENERATES INDIVIDUAL DYNAMIC OBJECT INSTANCES
        // =============================================================================
        /// <summary>
        /// Builds a single, self-contained dynamic object using ExpandoObject.
        /// Properties and methods attached here exist ONLY on the returned instance.
        /// </summary>
        private dynamic CreateDynamicParticle(string name, int initialScale, bool isVisible)
        {
            // 1. Allocate a standard dynamic memory container
            dynamic dynamicObject = new ExpandoObject();

            // 2. Dynamically assign state properties on the fly (no class definition needed)
            dynamicObject.ObjectName = name;
            dynamicObject.ScaleLevel = initialScale;
            dynamicObject.IsVisible = isVisible;

            // 3. Dynamically attach an Action delegate (a method that returns void).
            // This closure captures 'dynamicObject' so it can mutate its own ScaleLevel property when called.
            dynamicObject.ScaleUp = (Action<int>)((int multiplier) =>
            {
                dynamicObject.ScaleLevel *= multiplier;
            });

            // Return the newly constructed dynamic object instance
            return dynamicObject;
        }


        // =============================================================================
        // HELPER METHOD: AUDITS DYNAMIC PROPERTIES VIA IDICTIONARY
        // =============================================================================
        /// <summary>
        /// Casts an ExpandoObject to IDictionary to iterate through its dynamic members.
        /// </summary>
        private void InspectDynamicObject(string label, dynamic obj)
        {
            // Explicit cast exposes the underlying key-value store of the ExpandoObject
            var dictionaryView = (IDictionary<string, object>)obj;

            Console.WriteLine($"--- Inspecting {label} ---");

            foreach (var property in dictionaryView)
            {
                string propName = property.Key;    // e.g., "ObjectName", "ScaleLevel", "ScaleUp"
                object propValue = property.Value; // Holds the primitive data OR delegate pointer

                // Shows how key-value inspection works in runtime logging engines
                Console.WriteLine($" Key: {propName} | Value: {propValue}");
            }
        }
    }
}