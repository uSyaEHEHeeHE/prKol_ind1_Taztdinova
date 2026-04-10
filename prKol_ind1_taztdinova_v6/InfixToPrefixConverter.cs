using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prKol_ind1_taztdinova_v6
{
    internal class InfixToPrefixConverter
    {
        private Stack<char> stack;
        private string result;

        public string Convert(string infix)
        {
            string noSpaces = new string(infix.Where(c => c != ' ').ToArray());

            char[] arr1 = noSpaces.ToCharArray();
            char[] arr2 = arr1.Reverse().ToArray();
            string step1 = new string(arr2);

            string step2 = "";
            for (int i = 0; i < step1.Length; i++)
            {
                char c = step1[i];
                if (c == '(')
                    step2 += ')';
                else if (c == ')')
                    step2 += '(';
                else
                    step2 += c;
            }

            string step3 = ToPostfix(step2);

            char[] arr3 = step3.ToCharArray();
            char[] arr4 = arr3.Reverse().ToArray();
            string prefix = new string(arr4);

            return prefix;
        }

        private string ToPostfix(string expr)
        {
            Stack<char> stack = new Stack<char>();
            string result = "";

            for (int i = 0; i < expr.Length; i++)
            {
                char c = expr[i];

                if (char.IsLetterOrDigit(c))
                {
                    result += c;
                }
                else if (c == '(')
                {
                    stack.Push(c);
                }
                else if (c == ')')
                {
                    while (stack.Count > 0 && stack.Peek() != '(')
                    {
                        result += stack.Pop();
                    }
                    if (stack.Count > 0)
                    {
                        stack.Pop();
                    }
                }
                else if (IsOperator(c))
                {
                    while (stack.Count > 0 && Priority(stack.Peek()) >= Priority(c))
                    {
                        result += stack.Pop();
                    }
                    stack.Push(c);
                }
            }

            while (stack.Count > 0)
            {
                result += stack.Pop();
            }

            return result;
        }

        private bool IsOperator(char c)
        {
            return c == '+' || c == '-' || c == '*' || c == '/' || c == '^';
        }

        private int Priority(char op)
        {
            if (op == '^')
                return 3;
            else if (op == '*' || op == '/')
                return 2;
            else if (op == '+' || op == '-')
                return 1;
            else
                return 0;
        }
    }
}
