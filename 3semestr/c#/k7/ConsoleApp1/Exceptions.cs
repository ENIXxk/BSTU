using System;

namespace Exceptions
{
    public class CustomException : Exception
    {
        public CustomException(string message) : base(message) { }
    }
    public class ValidationException : CustomException
    {
        public ValidationException(string message) : base(message) { }
    }
    public class RangeException : CustomException
    {
        public RangeException(string message) : base(message) { }
    }
    public class NullException : ValidationException
    {
        public string Str { get; set; }
        public NullException(string str) : base("Значение не должно быть пустым: " + str)
        {
            Str = str;
        }
    }

    public class NameTooLongException : ValidationException
    {
        public NameTooLongException(string name)
            : base($"Имя '{name}' слишком длинное. Должно быть не более 15 символов.")
        {
        }
    }

    public class ExceptionOutOfRng : RangeException
    {
        public int Value { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }

        public ExceptionOutOfRng(int value, int min, int max)
            : base($"Значение {value} вне диапазона {min} --- {max}")
        {
            Value = value;
            Min = min;
            Max = max;
        }
    }
    public class InvalidNameException : ValidationException
    {
        public InvalidNameException(string message) : base(message) { }
    }

    public class InvalidIdException : ValidationException
    {
        public InvalidIdException(string message) : base(message) { }
    }
}