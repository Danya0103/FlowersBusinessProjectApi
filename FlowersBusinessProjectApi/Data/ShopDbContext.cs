using System;
using System.Collections.Generic;
using FlowersBusinessProjectApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FlowersBusinessProjectApi.Data;

public partial class ShopDbContext : DbContext
{
    public ShopDbContext()
    {
    }

    public ShopDbContext(DbContextOptions<ShopDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AssortmentInfo> AssortmentInfos { get; set; }

    public virtual DbSet<ClientInfo> ClientInfos { get; set; }

    public virtual DbSet<CustomerOrder> CustomerOrders { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Database=flowers_db;Username=postgres;Password=postgres");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AssortmentInfo>(entity =>
        {
            entity.HasKey(e => e.AssortmentId).HasName("assortment_info_pkey");

            entity.ToTable("assortment_info");

            entity.Property(e => e.AssortmentId).HasColumnName("assortment_id");
            entity.Property(e => e.AssortmentAvailability).HasColumnName("assortment_availability");
            entity.Property(e => e.AssortmentQuantity)
                .HasMaxLength(20)
                .HasColumnName("assortment_quantity");
            entity.Property(e => e.AssortmentShelfLife)
                .HasMaxLength(20)
                .HasColumnName("assortment_shelf_life");
            entity.Property(e => e.AssortmentTitle).HasColumnName("assortment_title");
            entity.Property(e => e.AssortmentUnitPrice)
                .HasMaxLength(20)
                .HasColumnName("assortment_unit_price");
        });

        modelBuilder.Entity<ClientInfo>(entity =>
        {
            entity.HasKey(e => e.ClientId).HasName("client_info_pkey");

            entity.ToTable("client_info");

            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.ClientName).HasColumnName("client_name");
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(50)
                .HasColumnName("payment_method");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .HasColumnName("phone_number");
            entity.Property(e => e.RequestDate)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("request_date");
        });

        modelBuilder.Entity<CustomerOrder>(entity =>
        {
            entity.HasKey(e => e.CustomerOrderId).HasName("customer_orders_pkey");

            entity.ToTable("customer_orders");

            entity.Property(e => e.CustomerOrderId).HasColumnName("customer_order_id");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.CustomerOrderDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("customer_order_date");
            entity.Property(e => e.CustomerOrderDescription).HasColumnName("customer_order_description");
            entity.Property(e => e.CustomerOrderNumber)
                .HasMaxLength(50)
                .HasColumnName("customer_order_number");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
