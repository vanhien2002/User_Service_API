using System;
using System.Collections.Generic;

namespace API_CurrencyRateSytem.Models.DBContextModel
{
    public partial class Currency
    {
        public Currency()
        {
            VcbExchangerates = new HashSet<VcbExchangerate>();
        }

        public string CurrencyCode { get; set; } = null!;
        public string? CurrencyName { get; set; }

        public virtual ICollection<VcbExchangerate> VcbExchangerates { get; set; }
    }
}
