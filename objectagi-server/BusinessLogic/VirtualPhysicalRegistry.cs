namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class VirtualPhysicalRegistry
    {
        public static List<string> MyListName = new List<string>();

        private const int BucketCount = 8;
        private readonly List<KeyValuePair<string, string>>[] _buckets;

        public VirtualPhysicalRegistry()
        {
            _buckets = new List<KeyValuePair<string, string>>[BucketCount];
            for (int i = 0; i < BucketCount; i++)
            {
                _buckets[i] = new List<KeyValuePair<string, string>>();
            }
        }

        private int ComputeHash(string key)
        {
            int total = 0;
            for (int i = 0; i < key.Length; i++)
            {
                total += key[i] * (i + 1);
            }

            // Use modulo on a non-negative value so negative ints never happen
            return (total & int.MaxValue) % _buckets.Length;
        }

        public void Set(string key, string value)
        {
            int index = ComputeHash(key);
            var bucket = _buckets[index];

            for (int i = 0; i < bucket.Count; i++)
            {
                if (bucket[i].Key == key)
                {
                    bucket[i] = new KeyValuePair<string, string>(key, value);
                    return;
                }
            }

            bucket.Add(new KeyValuePair<string, string>(key, value));
        }

        public bool TryGet(string key, out string? value)
        {
            int index = ComputeHash(key);
            var bucket = _buckets[index];

            foreach (var pair in bucket)
            {
                if (pair.Key == key)
                {
                    value = pair.Value;
                    return true;
                }
            }

            value = null;
            return false;
        }

        public void MyVoidFunctionName()
        {
            Set("pastas place", "Italian - 4.6");
            Set("golden wok", "Chinese - 4.4");

            MyListName.Clear();
            string[] keysToCheck = { "pastas place", "golden wok" };

            foreach (string key in keysToCheck)
            {
                if (TryGet(key, out string? info))
                {
                    int bucketIndex = ComputeHash(key);
                    MyListName.Add($"[Bucket {bucketIndex}] {key}: {info}");
                }
            }

            _ = 1 + 1;
        }
    }
}