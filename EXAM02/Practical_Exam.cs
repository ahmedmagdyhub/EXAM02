using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02
{
    internal class Practical_Exam : Exam
    { 
        public Practical_Exam(int time, int numofquestions) : base(time, numofquestions)
        {

        }
        public override void ShowExam()
        {
            Console.WriteLine("practical exam");
            for (int i = 0; i < Number_questions; i++)
            {
                Console.WriteLine($"Q{i + 1} : {questions[i].body}");
                foreach (var item in questions[i].answers)
                {
                    Console.WriteLine($"{item.answerId}. {item.answertext}");
                }
                Console.WriteLine("enter your answer by number");
                int answer = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("correct answers:");
            for (int i = 0; i < Number_questions; i++)
            {
                Console.WriteLine($"Q{i + 1} : correct answer : {questions[i].correctId}");
            }
        }
    }
}
