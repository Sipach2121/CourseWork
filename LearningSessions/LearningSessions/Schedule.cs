using System;

namespace LearningSessions
{
    public class Schedule
    {
        private List<Session> _elements = new();
        public bool IsEmpty => _elements.Count == 0;
        public IReadOnlyList<Session> Elements => _elements.AsReadOnly();


        public int TryAdd(int dayIndex, string groupInput, string teacherInput, string disciplineInput, int pairIndex, string placeInput)
        {
            try
            {
                Session sessiondata = new Session { Day = dayIndex, Group = groupInput, Teacher = teacherInput, Discipline = disciplineInput, Pair = pairIndex, Place = placeInput };
                int cause = Intersection(dayIndex, pairIndex, groupInput, teacherInput, placeInput, -1);
                if (cause == 1) return 1;
                if (cause == 2) return 2;
                if (cause == 3) return 3;
                _elements.Add(sessiondata);
                _elements.Sort(TimeSort);
                return 0;
            }
            catch 
            {
                return -1;
            }
        }

        public bool TryDelete(int idx)
        {
            if (idx < 0 || idx >= _elements.Count) return false;
            _elements.RemoveAt(idx);
            return true;
        }

        public bool NeedUpdate(string deletedElement)
        {
            for (int i=0; i<_elements.Count; i++)
            {
                if (_elements[i].Group == deletedElement || _elements[i].Teacher == deletedElement || _elements[i].Discipline == deletedElement) return true;
            }
            return false;
        }

        public int TryUpdate(string value, int idx, string prop, Catalog disciplinesCat, Catalog groupsCat, Catalog teachersCat)
        {
            try
            {
                if (idx < 0 || idx >= _elements.Count) return 4;
                if (prop == "discipline")
                {
                    disciplinesCat.TryAdd(value);
                    _elements[idx].Discipline = value;
                    return 0;
                }
                else if (prop == "teacher")
                {
                    teachersCat.TryAdd(value);
                    _elements[idx].Teacher = value;
                    return 0;
                }
                else if (prop == "group")
                {
                    int cause = Intersection(_elements[idx].Day, _elements[idx].Pair, value, _elements[idx].Teacher, _elements[idx].Place, idx);
                    if (cause == 1) return 1;
                    if (cause == 2) return 2;
                    if (cause == 3) return 3;
                    groupsCat.TryAdd(value);
                    _elements[idx].Group = value;
                    return 0;
                }
                else if (prop == "place")
                {
                    int cause = Intersection(_elements[idx].Day, _elements[idx].Pair, _elements[idx].Group, _elements[idx].Teacher, value, idx);
                    if (cause == 1) return 1;
                    if (cause == 2) return 2;
                    if (cause == 3) return 3;
                    _elements[idx].Place = value;
                    return 0;
                }
                else if (prop == "pair")
                {
                    if (!int.TryParse(value, out int pairValue)) pairValue = -1;
                    if (pairValue == -1) return -1;
                    int cause = Intersection(_elements[idx].Day, pairValue, _elements[idx].Group, _elements[idx].Teacher, _elements[idx].Place, idx);
                    if (cause == 1) return 1;
                    if (cause == 2) return 2;
                    if (cause == 3) return 3;
                    _elements[idx].Pair = pairValue;
                    _elements.Sort(TimeSort);
                    return 0;
                }
                else if (prop == "day")
                {
                    if (!int.TryParse(value, out int dayValue)) dayValue = -1;
                    if (dayValue == -1) return -1;
                    int cause = Intersection(dayValue, _elements[idx].Pair, _elements[idx].Group, _elements[idx].Teacher, _elements[idx].Place, idx);
                    if (cause == 1) return 1;
                    if (cause == 2) return 2;
                    if (cause == 3) return 3;
                    _elements[idx].Day = dayValue;
                    _elements.Sort(TimeSort);
                    return 0;
                }
                else return -1;
            }
            catch 
            {
                return -1;
            }
        }
        
        public int Intersection(int dayIndex, int pairIndex, string groupInput, string teacherInput, string placeInput, int skipIndex)
        {
            for (int i = 0; i < _elements.Count; i++)
            {
                if (i == skipIndex) continue;
                bool sameTime = dayIndex == _elements[i].Day && pairIndex == _elements[i].Pair;
                if (sameTime && groupInput == _elements[i].Group)
                {
                    return 1;
                }
                if (sameTime && teacherInput == _elements[i].Teacher)
                {
                    return 2;
                }
                if (sameTime && placeInput == _elements[i].Place)
                {
                    return 3;
                }
            }
            return 0;
        }

        public void ReplaceValue(string oldValue, string newValue, string prop)
        {
            for (int i = 0; i < _elements.Count; i++)
            {
                if (prop == "group" && _elements[i].Group == oldValue) _elements[i].Group = newValue;
                else if (prop == "teacher" && _elements[i].Teacher == oldValue) _elements[i].Teacher = newValue;
                else if (prop == "discipline" && _elements[i].Discipline == oldValue) _elements[i].Discipline = newValue;
            }
        }

        private int TimeSort(Session a, Session b)
        {
            int daydiff = a.Day - b.Day;
            if (daydiff == 0) return a.Pair - b.Pair;
            else return daydiff;
        }

        public bool TryClearElements(string answerValue, Catalog teachersCat, Catalog disciplinesCat, Catalog groupsCat)
        {
            if (answerValue == "N" || answerValue == "n") return false;
            else if (answerValue == "Y" || answerValue == "y")
            {
                _elements.Clear();
                teachersCat.Clear();
                disciplinesCat.Clear();
                groupsCat.Clear();
                return true;
            }
            else return false;
        }
    }
}
