using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Common;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentService.Infrastructure.Persistence;

public class PaymentDbContext: DbContext
{
    public PaymentDbContext(DbContextOptions<PaymentDbContext> options)
        : base(options) { }

    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 📌 Domain Event'leri DB'ye map etme — sadece memory'de
        modelBuilder.Ignore<DomainEvent>();
        modelBuilder.Ignore<PaymentCreatedDomainEvent>();
        modelBuilder.Ignore<PaymentCompletedDomainEvent>();
        modelBuilder.Ignore<PaymentFailedDomainEvent>();
        modelBuilder.Ignore<PaymentRefundedDomainEvent>();

        modelBuilder.Entity<Payment>(p =>
        {

            p.ToTable("payments");
            p.HasKey(p => p.Id);

            // 📌 VALUE OBJECT MAPPING — Owned Entity
            // Money ayrı tablo değil, payments tablosuna gömülür
            p.OwnsOne(x => x.Amount, m =>
            {
                m.Property(a => a.Amount)
                    .HasColumnName("amount")
                    .HasPrecision(18, 2);
                m.Property(a => a.Currency)
                    .HasColumnName("currency")
                    .HasMaxLength(3);
            });

            p.OwnsOne(x => x.CardNumber, c =>
              c.Property(cn => cn.Value)
                  .HasColumnName("card_number")
                  .HasMaxLength(16));

            p.Property(x => x.Status)
               .HasConversion<string>().HasMaxLength(20);
            p.Property(x => x.MerchantId).HasMaxLength(100);
            p.Property(x => x.FailureReason).HasMaxLength(500);
            p.Property(x => x.TransactionReference).HasMaxLength(100);

            // 📌 INDEX'LER — sık sorgulanan alanlar
            p.HasIndex(x => x.MerchantId).HasDatabaseName("ix_payments_merchant");
            p.HasIndex(x => x.Status).HasDatabaseName("ix_payments_status");
            // 📌 COMPOSITE INDEX — 1. kolon olamdan 2. sis tek basına olamaz
            p.HasIndex(x => new { x.MerchantId, x.CreatedAt })
                .HasDatabaseName("ix_payments_merchant_date");

            // 📌 PARTIAL INDEX — sadece Pending ödemeler
            // PostgreSQL'e özel: WHERE status = 'Pending'
            p.HasIndex(x => x.CreatedAt)
                .HasDatabaseName("ix_payments_pending_created")
                .HasFilter("\"Status\"= 'Pending'"); // ← Partial Index

        });
    }
}
