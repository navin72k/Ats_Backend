using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationGate.Entities
{
    public class Designation
    {
        public int? Id { get; set; }
        public string? DES_Code {  get; set; }
        public string? DES_NAME {  get; set; }
    }
}
