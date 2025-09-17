namespace WebApiAuth.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Sale")]
    public partial class Sale
    {
        public int Id { get; set; }

        [StringLength(50)]
        public string CustomerName { get; set; }

        [StringLength(100)]
        public string Address { get; set; }

        public decimal? GrandPrice { get; set; }
    }
}
