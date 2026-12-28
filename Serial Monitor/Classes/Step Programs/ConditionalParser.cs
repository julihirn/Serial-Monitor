using Serial_Monitor.Classes.Interpreter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serial_Monitor.Classes.Step_Programs {
    internal class ConditionalParser {
        private enum TokenType {
            End,
            Number,
            String,
            Identifier,
            Operator,
            OpenParen,
            CloseParen
        }

        private sealed class Token {
            public TokenType Type;
            public string Text;

            public Token(TokenType type, string text) {
                Type = type;
                Text = text;
            }
        }

        private readonly string _input;
        private readonly Func<string, string> _resolver;
        private int _position;
        private Token _current;

        public ConditionalParser(string input, Func<string, string> resolver) {
            _input = input ?? "";
            _resolver = resolver;
            _current = ReadToken();
        }

        public bool Evaluate() {
            object result = ParseOr();
            if (_current.Type != TokenType.End){
                throw new FormatException("Unexpected token: " + _current.Text);
            }
            return AsBoolean(result);
        }
        // OR: lowest precedence
        private object ParseOr() {
            object left = ParseAnd();

            while (Is("|") || Is("||")) {
                Next();
                object right = ParseAnd();
                left = AsBoolean(left) || AsBoolean(right);
            }
            return left;
        }

        // AND
        private object ParseAnd() {
            object left = ParseNot();

            while (Is("&") || Is("&&")) {
                Next();
                object right = ParseNot();
                left = AsBoolean(left) && AsBoolean(right);
            }

            return left;
        }

        // NOT
        private object ParseNot() {
            if (Is("~") || Is("!")) {
                Next();
                return !AsBoolean(ParseNot());
            }
            return ParseComparison();
        }

        // <, >, <=, >=, =, !=
        private object ParseComparison() {
            object left = ParseAdditive();
            if (_current.Type != TokenType.Operator){
                return left;
            }
            string op = _current.Text;
            if (op != "<" && op != ">" && op != "<=" && op != ">=" && op != "=" && op != "==" && op != "!="){
                return left;
            }
            Next();
            object right = ParseAdditive();
            switch (op) {
                case "=":
                case "==":
                    return object.Equals(left, right);

                case "!=":
                    return !object.Equals(left, right);

                case "<":
                    return AsNumber(left) < AsNumber(right);

                case ">":
                    return AsNumber(left) > AsNumber(right);

                case "<=":
                    return AsNumber(left) <= AsNumber(right);

                case ">=":
                    return AsNumber(left) >= AsNumber(right);
            }

            throw new FormatException("Invalid comparison.");
        }
        // Addition and subtraction
        private object ParseAdditive() {
            object left = ParseMultiplicative();
            while (Is("+") || Is("-")) {
                string op = _current.Text;
                Next();
                object right = ParseMultiplicative();
                if (op == "+") {
                    left = AsNumber(left) + AsNumber(right);
                }
                else {
                    left = AsNumber(left) - AsNumber(right);
                }
            }

            return left;
        }
        // Multiplication and division
        private object ParseMultiplicative() {
            object left = ParseUnary();
            while (Is("*") || Is("/")) {
                string op = _current.Text;
                Next();
                object right = ParseUnary();
                if (op == "*") {
                    left = AsNumber(left) * AsNumber(right);
                }
                else {
                    left = AsNumber(left) / AsNumber(right);
                }
            }
            return left;
        }
        // Positive and negative numbers
        private object ParseUnary() {
            if (Is("+")) {
                Next();
                return AsNumber(ParseUnary());
            }

            if (Is("-")) {
                Next();
                return -AsNumber(ParseUnary());
            }

            return ParsePrimary();
        }
        // Numbers, strings, variables, parentheses
        private object ParsePrimary() {
            Token token = _current;
            if (token.Type == TokenType.OpenParen) {
                Next();
                object result = ParseOr();
                if (_current.Type != TokenType.CloseParen) {
                    throw new FormatException("Missing ')'.");
                }
                Next();
                return result;
            }
            if (token.Type == TokenType.Number) {
                Next();
                return decimal.Parse(token.Text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture);
            }
            if (token.Type == TokenType.String) {
                Next();
                return token.Text;
            }
            if (token.Type == TokenType.Identifier) {
                Next();
                if (string.Equals(token.Text, "true", StringComparison.OrdinalIgnoreCase)) {
                    return true;
                }
                if (string.Equals(token.Text, "false", StringComparison.OrdinalIgnoreCase)) {
                    return false;
                }
                string value = _resolver(token.Text);
                if (value == null) {
                    throw new FormatException("Unknown variable: " + token.Text);
                }
                decimal number = 0.0m;
                if (decimal.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out number)) {
                    return number;
                }
                bool boolean;
                if (bool.TryParse(value, out boolean)) {
                    return boolean;
                }
                return value;
            }
            throw new FormatException("Unexpected token: " + token.Text);
        }

        private static decimal AsNumber(object value) {
            if (value is decimal) {
                return (decimal)value;
            }
            throw new FormatException("Expected a numeric value.");
        }
        private static bool AsBoolean(object value) {
            if (value is bool) {
                return (bool)value;
            }
            throw new FormatException("Expected a boolean expression.");
        }
        private bool Is(string op) {
            return _current.Type == TokenType.Operator &&
                   _current.Text == op;
        }
        private void Next() {
            _current = ReadToken();
        }
        // Tokenizer
        private Token ReadToken() {
            while (_position < _input.Length && char.IsWhiteSpace(_input[_position])) {
                _position++;
            }
            if (_position >= _input.Length) {
                return new Token(TokenType.End, "");
            }
            char c = _input[_position];
            // Parentheses
            if (c == '(' || c == ')') {
                _position++;
                return new Token(c == '(' ? TokenType.OpenParen : TokenType.CloseParen, c.ToString());
            }
            // Quoted strings
            if (c == '"' || c == '\'') {
                char quote = c;
                _position++;
                StringBuilder text = new StringBuilder();
                while (_position < _input.Length) {
                    char ch = _input[_position++];
                    if (ch == quote) {
                        return new Token(TokenType.String, text.ToString());
                    }
                    if (ch == '\\') {
                        if (_position >= _input.Length)
                            break;

                        char escaped = _input[_position++];

                        switch (escaped) {
                            case 'n': text.Append('\n'); break;
                            case 'r': text.Append('\r'); break;
                            case 't': text.Append('\t'); break;
                            default: text.Append(escaped); break;
                        }
                    }
                    else {
                        text.Append(ch);
                    }
                }
                throw new FormatException("Unterminated string.");
            }
            // Numbers
            if (char.IsDigit(c) || (c == '.' && _position + 1 < _input.Length && char.IsDigit(_input[_position + 1]))) {
                int start = _position;
                while (_position < _input.Length && char.IsDigit(_input[_position])) {
                    _position++;
                }
                if (_position < _input.Length && _input[_position] == '.') {
                    _position++;
                    while (_position < _input.Length && char.IsDigit(_input[_position])) {
                        _position++;
                    }
                }
                // Scientific notation, e.g. 1.5e3
                if (_position < _input.Length && (_input[_position] == 'e' || _input[_position] == 'E')) {
                    _position++;
                    if (_position < _input.Length && (_input[_position] == '+' || _input[_position] == '-')) {
                        _position++;
                    }
                    int exponentStart = _position;
                    while (_position < _input.Length && char.IsDigit(_input[_position])) {
                        _position++;
                    }
                    if (_position == exponentStart) {
                        throw new FormatException("Invalid numeric exponent.");
                    }
                }
                return new Token(TokenType.Number, _input.Substring(start, _position - start));
            }
            // Variables
            if (char.IsLetter(c) || c == '_') {
                int start = _position++;

                while (_position < _input.Length && (char.IsLetterOrDigit(_input[_position]) || _input[_position] == '_')) {
                    _position++;
                }
                return new Token(TokenType.Identifier, _input.Substring(start, _position - start));
            }
            if (_position + 1 < _input.Length) {
                string op = _input.Substring(_position, 2);

                if (op == "<=" || op == ">=" || op == "!=" || op == "==" || op == "&&" || op == "||") {
                    _position += 2;
                    return new Token(TokenType.Operator, op);
                }
            }
            // Single-character operators
            if ("<>=&|~!+-*/".IndexOf(c) >= 0) {
                _position++;
                return new Token(TokenType.Operator, c.ToString());
            }

            throw new FormatException("Invalid character: " + c);
        }
    }

}
