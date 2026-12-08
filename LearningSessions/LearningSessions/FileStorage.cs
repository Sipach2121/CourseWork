using System;

namespace LearningSessions
{
    public interface IStorage
    {
        bool TrySave(string path, Schedule schedule, Catalog teachers, Catalog groups, Catalog disciplines);
        bool TryLoad(string path, Schedule schedule, Catalog teachers, Catalog groups, Catalog disciplines);
    }

    public class FileStorage : IStorage
    {
        public string fileHeader = "day|pair|group|place|teacher|discipline";
        public bool TrySave(string pathValue, Schedule scheduleCat, Catalog teachersCat, Catalog groupsCat, Catalog disciplinesCat)
        {
            {
                string pathSchedule = pathValue + "\\schedule.txt";
                string pathTeacher = pathValue + "\\teacher.txt";
                string pathDiscipline = pathValue + "\\discipline.txt";
                string pathGroup = pathValue + "\\group.txt";
                string[] teachersData = new string[teachersCat.Elements.Count];
                for (int i = 0; i < teachersCat.Elements.Count; i++)
                {
                    teachersData[i] = teachersCat.Elements[i];
                }
                string[] groupsData = new string[groupsCat.Elements.Count];
                for (int i = 0; i < groupsCat.Elements.Count; i++)
                {
                    groupsData[i] = groupsCat.Elements[i];
                }
                string[] disciplinesData = new string[disciplinesCat.Elements.Count];
                for (int i = 0; i < disciplinesCat.Elements.Count; i++)
                {
                    disciplinesData[i] = disciplinesCat.Elements[i];
                }
                string[] scheduleData = new string[scheduleCat.Elements.Count];
                scheduleData[0] = fileHeader;
                for (int i = 1; i < scheduleCat.Elements.Count; i++)
                {
                    scheduleData[i+1] = scheduleCat.Elements[i].ToFileString();
                }
                try
                {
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
        }

        public bool TryLoad(string pathValue, Schedule scheduleCat, Catalog teachersCat, Catalog groupsCat, Catalog disciplinesCat)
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
                    for (int i = 0; i < teachersData.Length; i++)
                    {
                        teachersCat.TryAdd(teachersData[i]);
                    }
                    loadFlag = true;
                }
                if (File.Exists(pathDiscipline))
                {
                    string[] disciplinesData = new string[disciplinesCat.Elements.Count];
                    disciplinesData = File.ReadAllLines(pathDiscipline);
                    for (int i = 0; i < disciplinesData.Length; i++)
                    {
                        disciplinesCat.TryAdd(disciplinesData[i]);
                    }
                    loadFlag = true;
                }
                if (File.Exists(pathGroup))
                {
                    string[] groupsData = new string[groupsCat.Elements.Count];
                    groupsData = File.ReadAllLines(pathGroup);
                    for (int i = 0; i < groupsData.Length; i++)
                    {
                        groupsCat.TryAdd(groupsData[i]);
                    }
                    loadFlag = true;
                }
                if (File.Exists(pathSchedule))
                {
                    int k = 0;
                    string[] sessionData = File.ReadAllLines(pathSchedule);
                    int start = 0;
                    if (sessionData[0] == "day|pair|group|place|teacher|discipline") start = 1;
                    for (int i = start; i < sessionData.Length; i++)
                    {
                        string parts = sessionData[i];
                        string[] sessionDataParts = parts.Split('|', 6, StringSplitOptions.RemoveEmptyEntries);
                        if (sessionDataParts.Length < 6) continue;
                        else
                        {
                            try
                            {
                                if(!int.TryParse(sessionDataParts[0], out int dayIndex)) dayIndex = -1;
                                if(!int.TryParse(sessionDataParts[1], out int pairIndex)) pairIndex = -1;
                                if (pairIndex == -1 || dayIndex == -1) continue;
                                else
                                {
                                    if (scheduleCat.TryAdd(dayIndex, sessionDataParts[2], sessionDataParts[4], sessionDataParts[5], pairIndex, sessionDataParts[3]) != 0) continue;
                                    k++;
                                }
                            }
                            catch
                            {
                                continue;
                            }
                        }
                    }
                    if (k > 0) loadFlag = true;
                }
                if (loadFlag) return true;
                else return false;
            }
            catch
            {
                return false;
            }
        }
    }
}