using System;
using System.Collections.Generic;
using System.Text;

namespace NetGenericClassApp
{
    static class Examples
    {
        public static void GenericsWelcome()
        {
            Calc.Print<int, int>(20, 30);
            Calc.Print<string, string>("Bobby", "Smith");
            Calc.Print<int, string>(123, "Hello");

            Passanger<int> pass1 = new Passanger<int>();
            pass1.ID = 123;

            Passanger<string> pass2 = new Passanger<string>();
            pass2.ID = "AD-65432";

            Passanger<Passport> pass3 = new Passanger<Passport>();
            pass3.ID = new Passport() { Series = 65454, Number = 765564 };
        }
    }

    class Calc
    {
        public static void Print<T1, T2>(T1 a, T2 b)
        {
            Console.WriteLine(a.ToString(), b.ToString());
        }
    }


    class Passport
    {
        public int Series { get; set; }
        public int Number { get; set; }

    }
    class Passanger<T>
    {
        public T ID { get; set; }
        public string Name { get; set; }
    }


}
