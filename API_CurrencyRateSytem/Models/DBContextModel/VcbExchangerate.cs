using System;
using System.Collections.Generic;

namespace API_CurrencyRateSytem.Models.DBContextModel
{
    public partial class VcbExchangerate
    {
        public int Id { get; set; }
        public string BankCode { get; set; } = null!;
        public string CurrencyCode { get; set; } = null!;
        public decimal? Cashbuy { get; set; }
        public decimal? Transferbuy { get; set; }
        public decimal? Sell { get; set; }
        public DateTime DateCreated { get; set; }

        public virtual Bank BankCodeNavigation { get; set; } = null!;
        public virtual Currency CurrencyCodeNavigation { get; set; } = null!;
    }
}
