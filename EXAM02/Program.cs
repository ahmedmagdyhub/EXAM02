namespace EXAM02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine( "enter id of subject");
            int id = int.Parse(Console.ReadLine());

            Console.WriteLine("enter name of subject");
            string nameofsubject = Console.ReadLine();

            Subject subject = new Subject(id, nameofsubject);

            Console.WriteLine( "enter type of exam");
            string typeofexam = Console.ReadLine();

            Console.WriteLine( "enter time of (by minutes)");
            int timeofexam = int.Parse(Console.ReadLine());

            Console.WriteLine("enter number of questions");
            int numofquestions = int.Parse(Console.ReadLine());

            subject.CreatExam(typeofexam, timeofexam, numofquestions);
            Console.WriteLine( subject);

            for (int i = 0; i < numofquestions; i++)
            {
                Console.WriteLine("Header");
                string head = Console.ReadLine();
                Console.WriteLine("Body");
                string body = Console.ReadLine();
                Console.WriteLine("Mark");
                int mark = int.Parse(Console.ReadLine());
                Console.WriteLine("MCQ or TF");
                string Qtype = Console.ReadLine();
                Question question;
                if (Qtype == "TF")
                {
                    answers[] answers = new answers[]
                    {
                        new answers (1,"True"),
                        new answers (2,"False")
                    };
                    Console.WriteLine( "enter correct answer (by id)");
                    int correct = int.Parse(Console.ReadLine());
                    question = new trueORfalse(head, body, mark,correct );
                    question.answers = answers;
                }else
                {
                    Console.WriteLine( "how many choises ?");
                    int choises = int.Parse(Console.ReadLine());
                    answers[] answers = new answers[choises];
                    for (int j = 0; j < choises; j++)
                    {
                        Console.WriteLine( $"Enter choise {j+1} :");
                        answers[i] = new answers(j + 1, Console.ReadLine());
                        Console.WriteLine( "Enter Correct Answer (by Id)");
                    }
                    int correct = int.Parse(Console.ReadLine());
                        question = new MCQ(head, body, mark, answers, correct);
                    
                }
                subject.Examofsubject.questions[i] = question;
            }
            Console.WriteLine("Start Exam") ;
            subject.Examofsubject.ShowExam();

        }
    }
}
