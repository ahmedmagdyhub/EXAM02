using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02
{
    internal class Question
    {
        public string header { get ; set ; }
        public  string body { get; set; }
        public  int mark { get; set; }

        public answers[] answers { get; set; }
        public int correctId { get; set; }
        public Question(string header,string body,int mark)
        {
            this.header = header;
            this.body = body;
            this.mark = mark;
        }

    }
}
