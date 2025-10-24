using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02
{
    internal class Final_Exam : Exam
    {
        public Final_Exam(int time, int numofquestions):base(time ,numofquestions )
        {
             
        }
        public override void ShowExam()
        {
            int totalmark = 0;
            int studentmark=0;
            Console.WriteLine("final exam");
            for (int i =0;i< Number_questions; i++)
            {
                Console.WriteLine($"Q{i + 1} : {questions[i].body}");
                foreach (var item in questions[i].answers)
                {
                    Console.WriteLine($"{item.answerId}. {item.answertext}");
                }
                Console.WriteLine( "enter your answer by number");
                int answer = int.Parse(Console.ReadLine());
                totalmark += questions[i].mark;
                if(answer == questions[i].correctId) { studentmark += questions[i].mark; }
            }
            Console.WriteLine($"your grade : {studentmark/totalmark}");
            
        }
    }
}
