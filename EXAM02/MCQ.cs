using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02
{
    internal class MCQ : Question 
    {
        public MCQ(string header, string body, int mark, answers[] answers,int correctId) : base (header,body,mark)
        {
            this.answers = answers;
            this.correctId = correctId;
        }
    }
}
