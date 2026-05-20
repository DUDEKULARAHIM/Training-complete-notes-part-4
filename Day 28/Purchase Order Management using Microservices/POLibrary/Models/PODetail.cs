using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace POLibrary.Models
{
    [Table("PODetail")]
    [PrimaryKey("PONo", "ItemCode")]
    public class PODetail
    {
        [Column(TypeName = "CHAR(4)")]
        [ForeignKey("PONoNavigation")]
        public string PONo { get; set; }
        [Column(TypeName = "CHAR(3)")]
        [ForeignKey("ItemCodeNavigation")]
        public string ItemCode { get; set; }
        public int Quantity { get; set; }

        public virtual POMaster? PONoNavigation { get; set; }
        public virtual Item? ItemCodeNavigation { get; set; }
    }

}
