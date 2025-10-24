using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace EXAM02
{
    internal class Exam
    {
        public int Time_examMinute { get; set; }
        public int Number_questions { get; set; }
        public Question[] questions { get; set; }
        public Exam(int time ,int numofquestions)
        {
            this.Time_examMinute = time;
            this.Number_questions = numofquestions;
            this.questions = new Question[numofquestions];
        }

        public virtual  void ShowExam() { Console.WriteLine("show exam....."); }
    }
}
