using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace T8
{
    static class Functie0
    {
        public static Func<double, double> Parse(string text)
        {
            string s = (text ?? "").Replace(" ", "").Replace("\t", "").ToLowerInvariant();
            int current = 0;

            Func<double, double> result = expression();
            if (current < s.Length)
            {
                throw new FormatException($"caracter neasteptat '{s[current]}'");
            }
            return result;

            bool consume(char c)
            {
                if (current < s.Length && s[current] == c)
                {
                    current++;
                    return true;
                }
                return false;
            }

            // adunare, scadere
            Func<double, double> expression()
            {
                var st = term();
                while (true)
                {
                    var a = st;
                    if (consume('+')) 
                    { 
                        var b = term(); 
                        st = x => a(x) + b(x); 
                    }
                    else if (consume('-')) 
                    { 
                        var b = term();
                        st = x => a(x) - b(x); 
                    }
                    else 
                        return st;
                }
            }

            // inmultire, impartire + inmultire implicita (2x == 2*x)
            Func<double, double> term()
            {
                var st = factor();
                while (true)
                {
                    var a = st;
                    if (consume('*')) 
                    { 
                        var b = factor(); 
                        st = x => a(x) * b(x); 
                    }
                    else if (consume('/')) 
                    { 
                        var b = factor(); 
                        st = x => a(x) / b(x); 
                    }
                    else if (current < s.Length && (char.IsLetter(s[current]) || s[current] == '('))
                    {
                        var b = factor();
                        st = x => a(x) * b(x);
                    }
                    else return st;
                }
            }

            // semn, putere (-x^2 == -(x^2))
            Func<double, double> factor()
            {
                if (consume('-')) 
                { 
                    var a = factor(); 
                    return x => -a(x); 
                }
                if (consume('+'))
                {
                    return factor();
                }

                var baza = Primar();
                if (consume('^'))
                {
                    var exponent = factor();
                    return x => Math.Pow(baza(x), exponent(x));
                }
                return baza;
            }

            // numar, x, constanta, paranteza sau functie
            Func<double, double> Primar()
            {
                if (consume('('))
                {
                    var interior = expression();
                    if (!consume(')'))
                    {
                        throw new FormatException("lipseste ')'");
                    }
                    return interior;
                }

                int start = current;
                while (current < s.Length && (char.IsDigit(s[current]) || s[current] == '.'))
                {
                    current++;
                }
                if (current > start)
                {
                    string numar = s.Substring(start, current - start);
                    if (!double.TryParse(numar, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double v))
                    {
                        throw new FormatException($"numar invalid '{numar}'");
                    }
                    return x => v;
                }

                while (current < s.Length && char.IsLetter(s[current]))
                {
                    current++;
                }
                string nume = s.Substring(start, current - start);

                if (nume == "x")
                {
                    return x => x;
                }
                if (nume == "e")
                {
                    return x => Math.E;
                }
                if (nume == "pi")
                {
                    return x => Math.PI;
                }

                Func<double, double> f = nume switch
                {
                    "sin" => Math.Sin,
                    "cos" => Math.Cos,
                    "tan" => Math.Tan,
                    "exp" => Math.Exp,
                    "ln" => Math.Log,
                    "log" => Math.Log10,
                    "sqrt" => Math.Sqrt,
                    "abs" => Math.Abs,
                    _ => throw new FormatException(nume == "" ? "expresie incompleta sau caracter nepermis" : $"nume necunoscut '{nume}'")
                };

                if (!consume('('))
                {
                    throw new FormatException($"dupa '{nume}' trebuie '('");
                }
                var argument = expression();
                if (!consume(')'))
                {
                    throw new FormatException("lipseste ')'");
                }
                return x => f(argument(x));
            }
        }
    }
}
