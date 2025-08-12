using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prac.codingFeatures
{
    public interface Text
    {
        void print();
    }
    public class format : Text
    {
        public void print()
        {
            Console.WriteLine("Injection performed");
        }
    }
    public class ConstructorInjection
    {
        private Text _text;
        public ConstructorInjection(Text text) 
        {
           _text = text;
            _text.print();
        }
        public void print()
        {
            _text.print();
        }

    }
}
