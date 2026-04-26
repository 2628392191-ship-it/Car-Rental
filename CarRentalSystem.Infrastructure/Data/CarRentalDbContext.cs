using CarRentalSystem.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.Infrastructure.Data;

public class CarRentalDbContext : DbContext
{
    public CarRentalDbContext(DbContextOptions<CarRentalDbContext> options) : base(options)
    {
    }
    
    public DbSet<Store> Stores { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<BusVehicle> BusVehicles { get; set; }
    public DbSet<Maintenance> Maintenances { get; set; }
    public DbSet<BusOrder> BusOrders { get; set; }
    public DbSet<CUser> CUsers { get; set; }
    public DbSet<COrder> COrders { get; set; }
    public DbSet<Coupon> Coupons { get; set; }
    public DbSet<UserCoupon> UserCoupons { get; set; }
    public DbSet<OrderReview> OrderReviews { get; set; }
    public DbSet<UserFavorite> UserFavorites { get; set; }
    public DbSet<UserVerification> UserVerifications { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Store配置
        modelBuilder.Entity<Store>(entity =>
        {
            entity.ToTable("bus_store");
            entity.HasKey(e => e.StoreId);
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.StoreName).HasColumnName("store_name").HasMaxLength(100);
            entity.Property(e => e.Address).HasColumnName("address").HasMaxLength(255);
            entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(20);
            entity.Property(e => e.Status).HasColumnName("status");
        });
        
        // Admin配置
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.ToTable("sys_admin");
            entity.HasKey(e => e.AdminId);
            entity.Property(e => e.AdminId).HasColumnName("admin_id");
            entity.Property(e => e.Username).HasColumnName("username").HasMaxLength(50);
            entity.Property(e => e.Password).HasColumnName("password").HasMaxLength(100);
            entity.Property(e => e.RealName).HasColumnName("real_name").HasMaxLength(50);
            entity.Property(e => e.StoreId).HasColumnName("store_id");
            entity.Property(e => e.Role).HasColumnName("role").HasMaxLength(20);
            entity.Property(e => e.Status).HasColumnName("status");
            
            entity.HasOne(e => e.Store)
                .WithMany(s => s.Admins)
                .HasForeignKey(e => e.StoreId);
        });
        
        // Customer配置
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("bus_customer");
            entity.HasKey(e => e.CustomerId);
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(50);
            entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(20);
            entity.Property(e => e.IdCard).HasColumnName("id_card").HasMaxLength(18);
            entity.Property(e => e.DriverLicense).HasColumnName("driver_license").HasMaxLength(50);
            entity.Property(e => e.Status).HasColumnName("status");
        });
        
        // BusVehicle配置
        modelBuilder.Entity<BusVehicle>(entity =>
        {
            entity.ToTable("bus_vehicle");
            entity.HasKey(e => e.VehicleId);
            entity.Property(e => e.VehicleId).HasColumnName("vehicle_id");
            entity.Property(e => e.PlateNumber).HasColumnName("plate_number").HasMaxLength(20);
            entity.Property(e => e.Vin).HasColumnName("vin").HasMaxLength(50);
            entity.Property(e => e.BrandModel).HasColumnName("brand_model").HasMaxLength(100);
            entity.Property(e => e.CurrentMileage).HasColumnName("current_mileage");
            entity.Property(e => e.DailyPrice).HasColumnName("daily_price").HasColumnType("decimal(10,2)");
            entity.Property(e => e.CurrentStoreId).HasColumnName("current_store_id");
            entity.Property(e => e.Status).HasColumnName("status");
            
            entity.HasOne(e => e.CurrentStore)
                .WithMany(s => s.Vehicles)
                .HasForeignKey(e => e.CurrentStoreId);
        });
        
        // Maintenance配置
        modelBuilder.Entity<Maintenance>(entity =>
        {
            entity.ToTable("bus_maintenance");
            entity.HasKey(e => e.RecordId);
            entity.Property(e => e.RecordId).HasColumnName("record_id");
            entity.Property(e => e.VehicleId).HasColumnName("vehicle_id");
            entity.Property(e => e.Type).HasColumnName("type");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.Cost).HasColumnName("cost").HasColumnType("decimal(10,2)");
            entity.Property(e => e.HandlerAdminId).HasColumnName("handler_admin_id");
            
            entity.HasOne(e => e.Vehicle)
                .WithMany(v => v.MaintenanceRecords)
                .HasForeignKey(e => e.VehicleId);
        });
        
        // BusOrder配置
        modelBuilder.Entity<BusOrder>(entity =>
        {
            entity.ToTable("bus_order");
            entity.HasKey(e => e.OrderId);
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.OrderSn).HasColumnName("order_sn").HasMaxLength(64);
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.VehicleId).HasColumnName("vehicle_id");
            entity.Property(e => e.PickupStoreId).HasColumnName("pickup_store_id");
            entity.Property(e => e.ReturnStoreId).HasColumnName("return_store_id");
            entity.Property(e => e.RealReturnStoreId).HasColumnName("real_return_store_id");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.RealReturnDate).HasColumnName("real_return_date");
            entity.Property(e => e.TotalPrice).HasColumnName("total_price").HasColumnType("decimal(10,2)");
            entity.Property(e => e.ActualPay).HasColumnName("actual_pay").HasColumnType("decimal(10,2)");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Remark).HasColumnName("remark").HasMaxLength(255);
            
            entity.HasOne(e => e.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(e => e.CustomerId);
                
            entity.HasOne(e => e.Vehicle)
                .WithMany(v => v.Orders)
                .HasForeignKey(e => e.VehicleId);
        });
        
        // CUser配置
        modelBuilder.Entity<CUser>(entity =>
        {
            entity.ToTable("c_user");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(20);
            entity.Property(e => e.Password).HasColumnName("password").HasMaxLength(100);
            entity.Property(e => e.Nickname).HasColumnName("nickname").HasMaxLength(50);
            entity.Property(e => e.Avatar).HasColumnName("avatar").HasMaxLength(255);
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.IsVerified).HasColumnName("is_verified");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");

            entity.HasOne(e => e.Customer)
                .WithMany()
                .HasForeignKey(e => e.CustomerId);
        });
        
        // COrder配置
        modelBuilder.Entity<COrder>(entity =>
        {
            entity.ToTable("c_order");
            entity.HasKey(e => e.OrderId);
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.OrderSn).HasColumnName("order_sn").HasMaxLength(64);
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.BusOrderId).HasColumnName("bus_order_id");
            entity.Property(e => e.VehicleId).HasColumnName("vehicle_id");
            entity.Property(e => e.PickupStoreId).HasColumnName("pickup_store_id");
            entity.Property(e => e.ReturnStoreId).HasColumnName("return_store_id");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.RentalDays).HasColumnName("rental_days");
            entity.Property(e => e.DailyPrice).HasColumnName("daily_price").HasColumnType("decimal(10,2)");
            entity.Property(e => e.TotalPrice).HasColumnName("total_price").HasColumnType("decimal(10,2)");
            entity.Property(e => e.Deposit).HasColumnName("deposit").HasColumnType("decimal(10,2)");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.PaymentMethod).HasColumnName("payment_method").HasMaxLength(20);
            entity.Property(e => e.PaymentTime).HasColumnName("payment_time");
            entity.Property(e => e.CancelReason).HasColumnName("cancel_reason").HasMaxLength(255);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            
            entity.HasOne(e => e.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(e => e.UserId);
        });
        
        // Coupon配置
        modelBuilder.Entity<Coupon>(entity =>
        {
            entity.ToTable("c_coupon");
            entity.HasKey(e => e.CouponId);
            entity.Property(e => e.CouponId).HasColumnName("coupon_id");
            entity.Property(e => e.CouponName).HasColumnName("coupon_name").HasMaxLength(100);
            entity.Property(e => e.CouponType).HasColumnName("coupon_type");
            entity.Property(e => e.DiscountAmount).HasColumnName("discount_amount").HasColumnType("decimal(10,2)");
            entity.Property(e => e.DiscountRate).HasColumnName("discount_rate").HasColumnType("decimal(10,4)");
            entity.Property(e => e.MinAmount).HasColumnName("min_amount").HasColumnType("decimal(10,2)");
            entity.Property(e => e.TotalCount).HasColumnName("total_count");
            entity.Property(e => e.UsedCount).HasColumnName("used_count");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
        });

        // UserCoupon配置
        modelBuilder.Entity<UserCoupon>(entity =>
        {
            entity.ToTable("c_user_coupon");
            entity.HasKey(e => e.UserCouponId);
            entity.Property(e => e.UserCouponId).HasColumnName("user_coupon_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.CouponId).HasColumnName("coupon_id");
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.ReceivedAt).HasColumnName("received_at");
            entity.Property(e => e.UsedAt).HasColumnName("used_at");
        });

        // OrderReview配置
        modelBuilder.Entity<OrderReview>(entity =>
        {
            entity.ToTable("c_order_review");
            entity.HasKey(e => e.ReviewId);
            entity.Property(e => e.ReviewId).HasColumnName("review_id");
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.VehicleId).HasColumnName("vehicle_id");
            entity.Property(e => e.Rating).HasColumnName("rating");
            entity.Property(e => e.Content).HasColumnName("content").HasMaxLength(1000);
            entity.Property(e => e.Images).HasColumnName("images").HasMaxLength(2000);
            entity.Property(e => e.Reply).HasColumnName("reply").HasMaxLength(1000);
            entity.Property(e => e.ReplyTime).HasColumnName("reply_time");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
        });

        // UserFavorite配置
        modelBuilder.Entity<UserFavorite>(entity =>
        {
            entity.ToTable("c_user_favorite");
            entity.HasKey(e => e.FavoriteId);
            entity.Property(e => e.FavoriteId).HasColumnName("favorite_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.VehicleId).HasColumnName("vehicle_id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
        });

        // UserVerification配置
        modelBuilder.Entity<UserVerification>(entity =>
        {
            entity.ToTable("c_user_verification");
            entity.HasKey(e => e.VerificationId);
            entity.Property(e => e.VerificationId).HasColumnName("verification_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.RealName).HasColumnName("real_name").HasMaxLength(50);
            entity.Property(e => e.IdCard).HasColumnName("id_card").HasMaxLength(18);
            entity.Property(e => e.DriverLicense).HasColumnName("driver_license").HasMaxLength(50);
            entity.Property(e => e.IdCardFront).HasColumnName("id_card_front").HasMaxLength(255);
            entity.Property(e => e.IdCardBack).HasColumnName("id_card_back").HasMaxLength(255);
            entity.Property(e => e.DriverLicensePhoto).HasColumnName("driver_license_photo").HasMaxLength(255);
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.RejectReason).HasColumnName("reject_reason").HasMaxLength(255);
            entity.Property(e => e.VerifiedAt).HasColumnName("verified_at");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
        });
    }
}
