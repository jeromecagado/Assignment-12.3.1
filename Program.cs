namespace Assignment_12._3._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string s1 = "abbaca";
            string s2 = "azxxzy";

            Console.WriteLine($"{removeDuplicates(s1)}");
            Console.WriteLine($"{removeDuplicates(s2)}");
        }

        static string removeDuplicates(string s)
        {
            Stack<char> stack = new();
            foreach(var c in s)
            {
                if(stack.Count > 0 && stack.Peek() == c)
                {
                    stack.Pop();
                }
                else
                {
                    stack.Push(c);
                }
            }

            var arr = stack.ToArray();
            Array.Reverse(arr);
            return new string(arr);
        }
    }
}
