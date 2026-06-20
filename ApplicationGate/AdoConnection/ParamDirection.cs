using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
namespace ApplicationGate.AdoConnection
{
    public enum ParamDirection
    {
        Input,
        Output,
        InputOutput,
        ReturnValue
    }

    public class SpParameter
    {
        public string Name { get; init; } = default!;
        public object? Value { get; set; }
        public ParamDirection Direction { get; init; } = ParamDirection.Input;
        public DbType? DbType { get; init; }
        public int Size { get; init; }
    }
}
