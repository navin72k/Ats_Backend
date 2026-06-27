using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessModelLayer.EntityDto
{
    public class LocationMasterDto
    {
        public int? id { get; set; }
        public string? LOC_CODE { get; set; }
        public string? LOC_NAME { get; set; }
        public string? STATEID { get; set; }
    }
}
