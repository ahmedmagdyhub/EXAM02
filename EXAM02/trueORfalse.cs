using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAM02
{
    internal class trueORfalse: Question
    {
        public trueORfalse(string header, string body, int mark,int correctid):base(header ,body ,mark)
        {
            this.answers = new answers[]
            {
                new answers (1,"true"),
                new answers (2,"false")
            };
            this.correctId = correctid;

        }
    }
}
