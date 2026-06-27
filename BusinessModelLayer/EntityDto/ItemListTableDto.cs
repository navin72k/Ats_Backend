using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessModelLayer.EntityDto
{
    public class ItemListTableDto
    {
        public int? Id { get; set; }
        public string? ListType {  get; set; }
        public string? Item {  get; set; }
        public string? ItemDescription { get; set; }
    }
}
