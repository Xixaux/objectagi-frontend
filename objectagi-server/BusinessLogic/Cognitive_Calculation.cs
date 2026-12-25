using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    // TODO: As it's a real cognitive system, math recall is conducted through memory association, database SELECT operations where what's selected represents a math value, and compute iteration

    public class Cognitive_Calculation
    {
        public static List<string> CalculatedResult = new List<string>();
        public static List<string> CalculationExpression = new List<string>();

        public void CalculationProcess()
        {
            _ = 1 + 1;

            CalculatedResult.Clear();
            CalculatedResult.Add("2");

            CalculationExpression.Clear();
            CalculationExpression.Add("1 + 1");
        }
    }
}