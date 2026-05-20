using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ItemLibrary.Models
{
    [Table("Item")]
    public class Item
    {
        [Key]
        [Column(TypeName = "CHAR(3)")]
        public string ItemCode { get; set; }
        [Required]
        [Column(TypeName = "VARCHAR(30)")]
        public string ItemDescription { get; set; }
        [Column(TypeName = "MONEY")]
        public decimal ItemRate { get; set; }
    }
}
