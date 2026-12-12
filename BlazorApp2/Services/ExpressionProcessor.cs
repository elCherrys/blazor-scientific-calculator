using System.Text;
using System.Globalization;

namespace BlazorApp2.Services
{
    public class ExpressionProcessor
    {
        private readonly string _input;
        private int _position;

        public ExpressionProcessor(string input)
        {
            if (string .IsNullOrWhiteSpace(input))
                throw new ArgumentException("Expression cannot be empty.", nameof (input));
            _input = PreprocessInput(input.Replace(" ", ""));
            _position = 0;
        }

        public double Evaluate()
        {
            var result = ParseExpression(); 
            if (!IsEndOfInput()) 
                throw new InvalidOperationException("Unexpected characters at end of input");
            return result;
        }

        private double ParseExpression()
        {
            double result = ParseTerm();

            while (true)
            {
                switch (Peek())
                {
                    case '+':
                        Next();
                        result += ParseTerm();
                        break;
                    case '-':
                        Next();
                        result -= ParseTerm();
                        break;
                    default:
                        return result;
                }
            }
        }

        private double ParseTerm()
        {
            double result = ParseExponent();

            while (true)
            {
                switch (Peek())
                {
                    case '*':
                        Next();
                        result *= ParseExponent();
                        break;
                    case '/':
                        Next();
                        result /= ParseExponent();
                        break;
                    default:
                        return result;
                }
            }
        }

        private double ParseExponent()
        {
            double result = ParseFactor();
            if (Peek() == '^') 
            {
                Next();
                result = Math.Pow(result, ParseExponent());
            }

            return result;
        }

        private double ParseFactor()
        {

            if (Peek() == '-')
            {
                Next();
                return -ParseFactor();
            }

            double value = ParsePrimary();


            while (Peek() == '!')
            {
                Next();
                value = Factorial(value);
            }

            if (IsImplicitMultiplicationNext())
            {
                value *= ParseFactor();
            }

            return value;
        }

        private double ParsePrimary()
        {
            switch (Peek())
            {
                case '(':
                    return ParseParentheses();
                case 'π':
                    Next();
                    return Math.PI;
                case 'e':
                    Next();
                    return Math.E;
                case '√':
                    return ParseSquareRoot();
                default:
                    if (char.IsLetter(Peek()))
                        return ParseFunction();
                    return ParseNumber();
            }
        }

        private double ParseParentheses()
        {
            Next();
            double value = ParseExpression();
            if (Peek() != ')')
                throw new InvalidOperationException("Missing closing parenthesis");
            Next();
            return value;
        }

        private double ParseFunctionArguments(string targetName)
        {
            if (Peek() != '(')
                throw new InvalidOperationException ($"{targetName} requires parentheses");
            return ParseParentheses();
        }

        private double ParseSquareRoot()
        {
            Next();
            double arg = ParseFunctionArguments("√");
            return Math.Sqrt(arg);
        }

        private double ParseFunction()
        {
            string functionName = "";

            while (!IsEndOfInput() && char.IsLetter(Peek()))
                functionName += Next();

            double arg = ParseFunctionArguments($"Function {functionName}"); 

            return functionName.ToLower() switch
            {
                "sin" => Math.Sin(arg),
                "cos" => Math.Cos(arg),
                "tan" => Math.Tan(arg),
                "ln" => Math.Log(arg),
                "log" => Math.Log10(arg),
                _ => throw new InvalidOperationException($"Unknown function: {functionName}")
            };
        }

        private double ParseNumber()
        {
            string numberStr = "";


            while (!IsEndOfInput() && (char.IsDigit(Peek()) || Peek() == '.'))
                numberStr += Next();


            if (double.TryParse(numberStr, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double number))
                return number;

            throw new InvalidOperationException($"Invalid number format: {numberStr}");
        }


        private string PreprocessInput(string input)
        {
            var result = new StringBuilder();
            for (int i = 0; i < input.Length; i++)
            {
                char current = input[i];
                char next = i < input.Length - 1 ? input[i + 1] : '\0';

                result.Append(current);

                if (IsImplicitMultiplicationCase(current, next))
                {
                    result.Append('*');
                }
            }
            return result.ToString();
        }

        private bool IsImplicitMultiplicationCase(char current, char next)
        {
            return (IsOperand(current) && (next == '(' || next == 'π' || next == 'e' || next == '√' || char.IsLetter(next))) ||
                   ((current == ')' || current == 'π' || current == 'e') && (char.IsDigit(next) || next == '(' || next == 'π' || next == 'e' || next == '√' || char.IsLetter(next)));
        }
        private bool IsOperand(char c)
        {
            return char.IsDigit(c) || c == 'π' || c == 'e';
        }

        private bool IsImplicitMultiplicationNext()
        {
            char next = Peek();
            return next == '(' || next == 'π' || next == 'e' || next == '√' || char.IsDigit(next) || char.IsLetter(next);
        }

        private double Factorial(double n)
        {
            if (n < 0 || (n % 1) != 0)
                throw new InvalidOperationException("Factorial requires non-negative integer");

            if (n > 170)
                throw new InvalidOperationException("Factorial input is too large");

            double result = 1;
            for (int i = 2; i <= (int)n; i++)
            {
                result *= i;
            }

            return result;
        }

        private char Peek() =>
            _position < _input.Length ? _input[_position] : '\0';

        private bool IsEndOfInput() =>
            _position >= _input.Length;

        private char Next()
        {
            if (_position >= _input.Length)
                throw new InvalidOperationException("Unexpected end of input");

            return _input[_position++];
        }

    }
}
