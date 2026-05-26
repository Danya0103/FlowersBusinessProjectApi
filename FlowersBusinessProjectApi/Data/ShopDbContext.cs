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
        modelBuilder.HasPostgresEnum("payment_methods", new[] { "Cash", "Card" });

        modelBuilder.Entity<AssortmentInfo>(entity =>
        {
            entity.HasKey(e => e.AssortmentId).HasName("assortment_info_pkey");

            entity.ToTable("assortment_info");

            entity.Property(e => e.AssortmentId).HasColumnName("assortment_id");
            entity.Property(e => e.AssortmentAvailability).HasColumnName("assortment_availability");
            entity.Property(e => e.AssortmentQuantity).HasColumnName("assortment_quantity");
            entity.Property(e => e.AssortmentTitle).HasColumnName("assortment_title");
            entity.Property(e => e.AssortmentUnitPrice).HasColumnName("assortment_unit_price");
        });

        modelBuilder.Entity<ClientInfo>(entity =>
        {
            entity.HasKey(e => e.ClientId).HasName("client_info_pkey");

            entity.ToTable("client_info");

            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.ClientBlock).HasColumnName("client_block");
            entity.Property(e => e.ClientName).HasColumnName("client_name");
            entity.Property(e => e.ClientPhoneNumber)
                .HasMaxLength(13)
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
            entity.Property(e => e.CustomerClientId).HasColumnName("customer_client_id");
            entity.Property(e => e.CustomerOrderDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("customer_order_date");
            entity.Property(e => e.CustomerOrderDescription).HasColumnName("customer_order_description");
            entity.Property(e => e.CustomerOrderPrice).HasColumnName("customer_order_price");

            entity.HasOne(d => d.CustomerClient).WithMany(p => p.CustomerOrders)
                .HasForeignKey(d => d.CustomerClientId)
                .HasConstraintName("customer_orders_customer_client_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
