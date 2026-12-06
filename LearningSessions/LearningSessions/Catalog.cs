using System;

namespace LearningSessions
{
    public class Catalog
    {
        private List<string> _elements = new();
        public string Name { get; set; }


        public bool IsEmpty => _elements.Count == 0;
        public IReadOnlyList<string> Elements => _elements.AsReadOnly();


        public bool TryAdd(string value)
        {
            if (_elements.Contains(value)) return false;
            _elements.Add(value);
            return true;
        }

        public bool TryDelete(int idx)
        {
            if (idx < 0 || idx > _elements.Count) return false;
            _elements.RemoveAt(idx);
            return true;
        }
        
        public bool TryUpdate(string value, int idx)
        {
            if (idx < 0 || idx > _elements.Count) return false;
            _elements[idx] = value;
            return true;
        }
        
        public bool NeedAdd(string value)
        {
            if (_elements.Contains(value)) return false;
            _elements.Add(value);
            return true;
        }

        public void Clear()
        {
            _elements.Clear();
        }
    }
}