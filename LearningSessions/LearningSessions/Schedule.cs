using System;

namespace LearningSessions
{
    internal class Schedule
    {
        private List<Session> _elements = new();

        public bool IsEmpty => _elements.Count == 0;
        public IReadOnlyList<Session> Elements => _elements.AsReadOnly();


        public bool TryAdd(int dayIndex, string groupInput, string teacherInput, string disciplineInput, int pairIndex, string placeInput)
        {
            Session sessiondata = new Session { Day = dayIndex, Group = groupInput, Teacher = teacherInput, Discipline = disciplineInput, Pair = pairIndex, Place = placeInput };
            if (_elements.Contains(sessiondata)) return false;
            _elements.Add(sessiondata);
            _elements.Sort(TimeSort);
            return true;
        }

        public bool TryDelete(int idx)
        {
            if (idx < 0 || idx > _elements.Count) return false;
            _elements.RemoveAt(idx);
            return true;
        }

        public bool TryUpdate(string value, int idx, string prop)
        {
            if (prop == "discipline")
            {
                _elements[idx].Discipline = value;
                return true;
            }
            else if (prop == "teacher")
            {
                _elements[idx].Teacher = value;
                return true;
            }
            else if (prop == "group")
            {
                if (Intersection(_elements[idx].Day, _elements[idx].Pair, value, _elements[idx].Teacher, _elements[idx].Place, idx)) return false;
                _elements[idx].Group = value;
                return true;
            }
            else if (prop == "pair")
            {
                int pairValue = Parse(value);
                if (pairValue == -1) return false;
                if (Intersection(_elements[idx].Day, pairValue, _elements[idx].Group, _elements[idx].Teacher, _elements[idx].Place, idx)) return false;
                _elements[idx].Pair = pairValue;
                _elements.Sort(TimeSort);
                return true;
            }
            else if (prop == "day")
            {
                int dayValue = Parse(value);
                if (dayValue == -1) return false;
                if (Intersection(dayValue, _elements[idx].Pair, _elements[idx].Group, _elements[idx].Teacher, _elements[idx].Place, idx)) return false;
                _elements[idx].Day = dayValue;
                _elements.Sort(TimeSort);
                return true;
            }
            else if (prop == "place")
            {
                if (Intersection(_elements[idx].Day, _elements[idx].Pair, _elements[idx].Group, _elements[idx].Teacher, value, idx)) return false;
                _elements[idx].Place = value;
                return true;
            }
            else return false;
        }

        public bool TrySave(string pathValue, Catalog teachersCat, Catalog groupsCat, Catalog disciplinesCat)
        {
            try
            {
                string pathSchedule = pathValue + "\\schedule.txt";
                string pathTeacher = pathValue + "\\teacher.txt";
                string pathDiscipline = pathValue + "\\discipline.txt";
                string pathGroup = pathValue + "\\group.txt";
                string[] scheduleData = new string[_elements.Count];
                string[] teachersData = new string[teachersCat.Elements.Count];
                string[] groupsData = new string[groupsCat.Elements.Count];
                string[] disciplinesData = new string[disciplinesCat.Elements.Count];
                for (int i = 0; i < _elements.Count; i++)
                {
                    scheduleData[i] = _elements[i].ToFileString();
                }
                File.WriteAllLines(pathSchedule, scheduleData);
                File.WriteAllLines(pathTeacher, teachersData);
                File.WriteAllLines(pathGroup, groupsData);
                File.WriteAllLines(pathDiscipline, disciplinesData);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool TryLoad(string pathValue, Catalog teachersCat, Catalog groupsCat, Catalog disciplinesCat)
        {
            try
            {
                string pathSchedule = pathValue + "\\schedule.txt";
                string pathTeacher = pathValue + "\\teacher.txt";
                string pathDiscipline = pathValue + "\\discipline.txt";
                string pathGroup = pathValue + "\\group.txt";
                bool loadFlag = false;
                if (File.Exists(pathTeacher))
                {
                    string[] teachersData = new string[teachersCat.Elements.Count];
                    teachersData = File.ReadAllLines(pathTeacher);
                    loadFlag = true;
                }
                if (File.Exists(pathDiscipline))
                {
                    string[] disciplinesData = new string[disciplinesCat.Elements.Count];
                    disciplinesData = File.ReadAllLines(pathDiscipline);
                    loadFlag = true;
                }
                if (File.Exists(pathGroup))
                {
                    string[] groupsData = new string[groupsCat.Elements.Count];
                    groupsData = File.ReadAllLines(pathGroup);
                    loadFlag = true;
                }
                if (File.Exists(pathSchedule))
                {
                    int k = 0;
                    string[] sessionData = File.ReadAllLines(pathSchedule);
                    for (int i = 0; i < sessionData.Length; i++)
                    {
                        string parts = sessionData[i];
                        string[] sessionDataParts = parts.Split('|', 6, StringSplitOptions.RemoveEmptyEntries);
                        if (sessionDataParts.Length < 6) return false;
                        else
                        {
                            int dayIndex = Parse(sessionDataParts[0]);
                            int pairIndex = Parse(sessionDataParts[1]);
                            if (pairIndex == -1 || dayIndex == -1) return false;
                            else
                            {
                                _elements.Add(new Session { Day = Parse(sessionDataParts[0]), Pair = Parse(sessionDataParts[1]), Group = sessionDataParts[2], Place = sessionDataParts[3], Teacher = sessionDataParts[4], Discipline = sessionDataParts[5] });
                                k++;
                            }
                        }
                    }
                    if (k > 0) loadFlag = true;
                    _elements.Sort(TimeSort);
                }
                if (loadFlag) return true;
                else return false;
            }
            catch
            {
                return false;
            }
        }

        public bool Intersection(int dayIndex, int pairIndex, string groupInput, string teacherInput, string placeInput, int skipIndex)
        {
            for (int i = 0; i < _elements.Count; i++)
            {
                if (i == skipIndex) continue;
                bool sameTime = dayIndex == _elements[i].Day && pairIndex == _elements[i].Pair;
                if (sameTime && groupInput == _elements[i].Group)
                {
                    return true;
                }
                if (sameTime && teacherInput == _elements[i].Teacher)
                {
                    return true;
                }
                if (sameTime && placeInput == _elements[i].Place)
                {
                    return true;
                }
            }
            return false;
        }

        public int TimeSort(Session a, Session b)
        {
            int daydiff = a.Day - b.Day;
            if (daydiff == 0) return a.Pair - b.Pair;
            else return daydiff;
        }

        public int Parse(string inputLine)
        {
            if (!int.TryParse(inputLine, out int result))
            {
                return -1;
            }
            else return result;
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
