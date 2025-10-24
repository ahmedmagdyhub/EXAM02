using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02
{
    internal class Subject
    {
        public int SubjectId;
        public string SubjectName;
        public Exam Examofsubject;

        public Subject(int id,string name)
        {
            this.SubjectId = id;
            this.SubjectName = name;
        }
        public void CreatExam(string typeexam,int timeminute,int numofquestions )
        {
        if(typeexam.ToLower() == "final") { Examofsubject = new Final_Exam(timeminute, numofquestions); }
        else if (typeexam .ToLower() == "practical") { Examofsubject = new Practical_Exam(timeminute, numofquestions); }
        else Console.WriteLine( "invalid ");

        }
        public override string ToString()
        {
            return $"Subject : {SubjectName} (ID : {SubjectId}";
        }
    }
}
