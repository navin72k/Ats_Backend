using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Reflection.Metadata;

namespace ApplicationGate.AdoConnection
{
    public class SpCommand
    {
        public string CommandText { get; set; } = default!;
        public CommandType CommandType { get; set; } = CommandType.StoredProcedure;
        public List<SpParameter> Parameters { get; } = new();
        public void AddParameter(string name, object? value, ParamDirection Direction = ParamDirection.Input, DbType? dbType = null, int size = 0)
        {
            Parameters.Add(new SpParameter
            {
                Name = name,
                Value = value,
                Direction= Direction,
                DbType=dbType,
                Size=size
            });
        }

        public T? GetOutputValue<T>(string name)
        {
            var param=Parameters.FirstOrDefault(p=>p.Name == name);
            if(param.Value is null || param.Value == DBNull.Value)
            {
                return default;
            }
            return (T)Convert.ChangeType(param.Value, typeof(T));
        }
    }
    
}

