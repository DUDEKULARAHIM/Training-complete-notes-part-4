using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace POLibrary.Models
{
    [Table("Item")]
    public class Item
    {
        [Key]
        [Column(TypeName = "CHAR(3)")]
        public string ItemCode { get; set; }
        public virtual ICollection<PODetail> PODetails { get; set; } = new List<PODetail>();
    }
}
