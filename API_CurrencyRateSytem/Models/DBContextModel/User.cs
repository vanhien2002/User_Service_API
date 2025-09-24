using System;
using System.Collections.Generic;

namespace API_CurrencyRateSytem.Models.DBContextModel
{
    public partial class User
    {
        public int Id { get; set; }
        public string UserName { get; set; } = null!;
        public string PassWord { get; set; } = null!;
        public int? Active { get; set; }
        public DateTime? CreateDate { get; set; }
    }
}
