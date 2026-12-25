using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;


// The architectural rule for Self Awareness simulation is that the programming functions need to be as close to "holding up a mirror" to the actual cognitive functions and sending them to an eHumans self-awareness as possible. 

// Executes AS_A() and returns an in-memory Dictionary<string, object?> with a
// deep-copied snapshot of the class's fields and properties (not written to console/disk):
// - "AgreementFocalPointObjects": new List<string> { "the", "sunshine", "lasted", "longer", "than", "expected" }
// - "InvokedAgreementObjects": new List<string> { "sunshine" }
// - "CombinedAgreementText": "the sunshine lasted longer than expected"
// - "CombinedInvokedText": "sunshine"

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class SelfAwarenessFramework
    {
        public static string TestSource { get; set; } = string.Empty;

        public static Dictionary<string, object?> ExecuteAndDeepCopy(object targetInstance, string methodName)
        {
            if (targetInstance == null)
                throw new ArgumentNullException(nameof(targetInstance));

            Type targetType = targetInstance.GetType();
            TestSource = targetType.FullName ?? targetType.Name;

            MethodInfo method = targetType.GetMethod(
                methodName,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static
            ) ?? throw new MissingMethodException(targetType.Name, methodName);

            method.Invoke(method.IsStatic ? null : targetInstance, null);

            var snapshot = new Dictionary<string, object?>();
            BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

            foreach (FieldInfo field in targetType.GetFields(flags))
            {
                if (field.Name.Contains("k__BackingField")) continue;
                object? rawValue = field.GetValue(field.IsStatic ? null : targetInstance);
                snapshot[field.Name] = DeepCloneValue(rawValue);
            }

            foreach (PropertyInfo prop in targetType.GetProperties(flags))
            {
                if (!prop.CanRead || prop.GetIndexParameters().Length > 0) continue;
                MethodInfo? getter = prop.GetGetMethod(nonPublic: true);
                if (getter == null) continue;
                object? rawValue = prop.GetValue(getter.IsStatic ? null : targetInstance);
                snapshot[prop.Name] = DeepCloneValue(rawValue);
            }

            return snapshot;
        }

        private static object? DeepCloneValue(object? value)
        {
            if (value == null) return null;
            Type type = value.GetType();

            if (type.IsValueType || value is string)
                return value;

            if (value is List<string> stringList)
                return new List<string>(stringList);

            string json = JsonSerializer.Serialize(value, type);
            return JsonSerializer.Deserialize(json, type);
        }
    }
}