using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace API_CurrencyRateSytem.Models.DBContextModel
{
    public partial class CurrencyRateSystemContext : DbContext
    {
        public CurrencyRateSystemContext()
        {
        }

        public CurrencyRateSystemContext(DbContextOptions<CurrencyRateSystemContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Bank> Banks { get; set; } = null!;
        public virtual DbSet<Currency> Currencies { get; set; } = null!;
        public virtual DbSet<MbExchangerate> MbExchangerates { get; set; } = null!;
        public virtual DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
        public virtual DbSet<User> Users { get; set; } = null!;
        public virtual DbSet<VcbExchangerate> VcbExchangerates { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=CurrencyRateSystem;Username=postgres;Password=123");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Bank>(entity =>
            {
                entity.HasKey(e => e.BankCode)
                    .HasName("banks_pkey");

                entity.ToTable("banks");

                entity.Property(e => e.BankCode)
                    .HasMaxLength(500)
                    .HasColumnName("bank_code");

                entity.Property(e => e.BankName)
                    .HasMaxLength(500)
                    .HasColumnName("bank_name");

                entity.Property(e => e.SwiftCode)
                    .HasMaxLength(500)
                    .HasColumnName("swift_code");
            });

            modelBuilder.Entity<Currency>(entity =>
            {
                entity.HasKey(e => e.CurrencyCode)
                    .HasName("currencies_pkey");

                entity.ToTable("currencies");

                entity.Property(e => e.CurrencyCode)
                    .HasMaxLength(500)
                    .HasColumnName("currency_code");

                entity.Property(e => e.CurrencyName)
                    .HasMaxLength(500)
                    .HasColumnName("currency_name");
            });

            modelBuilder.Entity<MbExchangerate>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("mb_exchangerates");

                entity.Property(e => e.BankCode)
                    .HasMaxLength(500)
                    .HasColumnName("bank_code");

                entity.Property(e => e.BuyBankTransfer)
                    .HasPrecision(18, 2)
                    .HasColumnName("buy_bank_transfer");

                entity.Property(e => e.BuyCash)
                    .HasPrecision(18, 2)
                    .HasColumnName("buy_cash");

                entity.Property(e => e.CurrencyCode)
                    .HasMaxLength(500)
                    .HasColumnName("currency_code");

                entity.Property(e => e.DateCreated)
                    .HasColumnType("timestamp without time zone")
                    .HasColumnName("date_created")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.SellBankTransfer)
                    .HasPrecision(18, 2)
                    .HasColumnName("sell_bank_transfer");

                entity.Property(e => e.SellCash)
                    .HasPrecision(18, 2)
                    .HasColumnName("sell_cash");
            });

            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.ToTable("RefreshToken");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Active).HasDefaultValueSql("1");

                entity.Property(e => e.CreateDate)
                    .HasColumnType("timestamp without time zone")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("User");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Active).HasDefaultValueSql("1");

                entity.Property(e => e.CreateDate)
                    .HasColumnType("timestamp without time zone")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            modelBuilder.Entity<VcbExchangerate>(entity =>
            {
                entity.ToTable("vcb_exchangerates");

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .HasDefaultValueSql("nextval('exchangerates_id_seq'::regclass)");

                entity.Property(e => e.BankCode)
                    .HasMaxLength(500)
                    .HasColumnName("bank_code");

                entity.Property(e => e.Cashbuy)
                    .HasPrecision(18, 2)
                    .HasColumnName("cashbuy");

                entity.Property(e => e.CurrencyCode)
                    .HasMaxLength(500)
                    .HasColumnName("currency_code");

                entity.Property(e => e.DateCreated)
                    .HasColumnType("timestamp without time zone")
                    .HasColumnName("date_created")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.Sell)
                    .HasPrecision(18, 2)
                    .HasColumnName("sell");

                entity.Property(e => e.Transferbuy)
                    .HasPrecision(18, 2)
                    .HasColumnName("transferbuy");

                entity.HasOne(d => d.BankCodeNavigation)
                    .WithMany(p => p.VcbExchangerates)
                    .HasForeignKey(d => d.BankCode)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("fk_exchangerates_bankcode");

                entity.HasOne(d => d.CurrencyCodeNavigation)
                    .WithMany(p => p.VcbExchangerates)
                    .HasForeignKey(d => d.CurrencyCode)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("fk_exchangerates_currencycode");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
