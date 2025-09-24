using System;
using System.Collections.Generic;

namespace API_CurrencyRateSytem.Models.DBContextModel
{
    public partial class Bank
    {
        public Bank()
        {
            VcbExchangerates = new HashSet<VcbExchangerate>();
        }

        public string BankCode { get; set; } = null!;
        public string BankName { get; set; } = null!;
        public string SwiftCode { get; set; } = null!;

        public virtual ICollection<VcbExchangerate> VcbExchangerates { get; set; }
    }
}
