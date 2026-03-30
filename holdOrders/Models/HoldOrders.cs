namespace holdOrders.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Roll.qr_HoldOrders")]
    public partial class HoldOrders
    {
        [StringLength(20)]
        public string OrderID { get; set; }

        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(25)]
        public string CustID { get; set; }

        public int? TotalItemsRequired { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DateEntered { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DueDate { get; set; }

        [StringLength(100)]
        public string SpecID { get; set; }

        public int? ProductLink { get; set; }

        public int? RevisionNumber { get; set; }

        [StringLength(80)]
        public string CADDrawingID { get; set; }

        [Key]
        [Column(Order = 0)]
        public string Clishe { get; set; }

        [Key]
        [Column(Order = 1)]
        public string ClisheStatus { get; set; }

        [Key]
        [Column(Order = 2)]
        public string BMC { get; set; }

        [Key]
        [Column(Order = 3)]
        public string BMCStatus { get; set; }

        [Key]
        [Column(Order = 4)]
        public string DieCut { get; set; }

        [Key]
        [Column(Order = 5)]
        public string DieCutStatus { get; set; }

        [StringLength(25)]
        public string SalesCode { get; set; }

        [StringLength(100)]
        public string RepName { get; set; }
    }
}
