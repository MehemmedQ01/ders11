namespace ders11
{
    internal class Program
    {
        public delegate void Func(string data);
        public class MyClass
        {
            public MyClass()
            {

            }
            public MyClass(string str)
            {

            }
            public void Space(string str)
            {
                string result = "";
                foreach (char c in str)
                {
                    result += c + "_";
                }
                Console.WriteLine(result);
            }
            public void Reverse(string str)
            {
                Console.WriteLine(str.Reverse().ToArray());
            }
        }
        class Run : MyClass
        {
            public Run()
            {

            }
            public Run(string str) : base(str)
            {

            }
            public void runFunc(Func argument, string data)
            {
                Space(data);
                Reverse(data);
            }
        }
        static void Main(string[] args)
        {
            Console.Write("Enter string: ");
            var str = Console.ReadLine();
            MyClass cls = new MyClass(str);
            Func funcDell = new Func(cls.Reverse);
            Run run = new Run();
            run.runFunc(funcDell, str);

        }
    }
}
