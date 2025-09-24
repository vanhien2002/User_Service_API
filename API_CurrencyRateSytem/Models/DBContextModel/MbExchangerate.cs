using System;
using System.Collections.Generic;

namespace API_CurrencyRateSytem.Models.DBContextModel
{
    public partial class MbExchangerate
    {
        public int Id { get; set; }
        public string BankCode { get; set; } = null!;
        public string CurrencyCode { get; set; } = null!;
        public decimal? BuyCash { get; set; }
        public decimal? BuyBankTransfer { get; set; }
        public decimal? SellBankTransfer { get; set; }
        public decimal? SellCash { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
