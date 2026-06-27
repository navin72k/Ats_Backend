using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessModelLayer.EntityDto
{
    public class CountryDto
    {
        public int? id { get; set; }
        public string? COUNTRY_NAME { get; set; }
        public string? ALPHA2_CODE { get; set; }
        public string? ALPHA3_CODE { get; set; }
        public string? NUM_CODE { get; set; }
    }
}
