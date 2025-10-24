using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02
{
    internal class answers
    {
        public  int answerId { get; set; }
        public  string answertext { get; set; }
        public answers(int id,string text)
        {
            this.answerId = id;
            this.answertext = text;
        }
        public override string ToString()
        {
            return $"{answerId } : {answertext}";
        }
    }
}
