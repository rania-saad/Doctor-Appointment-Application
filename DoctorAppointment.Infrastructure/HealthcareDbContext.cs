using DoctorAppointment.Domain.Models;
using DoctorAppointment.Infrastructure.Data;
using DoctorAppointment.Infrastructure.Seeders;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DoctorAppointment.Domain.Enum;
namespace DoctorAppointment.Infrastructure
{
    /// <summary>
    /// Main database context for the Healthcare Appointment System
    /// Inherits from IdentityDbContext for ASP.NET Core Identity integration
    /// </summary>
    public class HealthcareDbContext : IdentityDbContext<User, IdentityRole<string>, string>
    {
        public HealthcareDbContext(DbContextOptions<HealthcareDbContext> options) : base(options)
        {
        }

        #region DbSets - Entity Collections

        // User Management
        public DbSet<Otp> Otps { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        // Doctor Management
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<DoctorAvailability> DoctorAvailabilities { get; set; }
        public DbSet<DoctorReview> DoctorReviews { get; set; }

        // Patient Management
        public DbSet<Patient> Patients { get; set; }
        public DbSet<PatientFavorite> PatientFavorites { get; set; }
        public DbSet<SearchHistory> SearchHistories { get; set; }

        // Booking & Payment Management
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<Deposit> Deposits { get; set; }

        // Communication System
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        // Content Management
        public DbSet<Faq> Faqs { get; set; }
        public DbSet<PrivacyPolicy> PrivacyPolicies { get; set; }

        // System Management
        public DbSet<SystemLog> SystemLogs { get; set; }

        #endregion

        #region Model Configuration

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure Identity tables
            base.OnModelCreating(modelBuilder);

            // Configure Identity table names
            ConfigureIdentityTables(modelBuilder);

            // Configure application entities
            ConfigureUserEntity(modelBuilder);
            ConfigureOtpEntity(modelBuilder);
            ConfigureRefreshTokenEntity(modelBuilder);
            ConfigureDoctorEntity(modelBuilder);
            ConfigureDoctorAvailabilityEntity(modelBuilder);
            ConfigureDoctorReviewEntity(modelBuilder);
            ConfigurePatientEntity(modelBuilder);
            ConfigurePatientFavoriteEntity(modelBuilder);
            ConfigureSearchHistoryEntity(modelBuilder);
            ConfigureBookingEntity(modelBuilder);
            ConfigurePaymentEntity(modelBuilder);
            ConfigurePaymentMethodEntity(modelBuilder);
            ConfigureDepositEntity(modelBuilder);
            ConfigureConversationEntity(modelBuilder);
            ConfigureMessageEntity(modelBuilder);
            ConfigureNotificationEntity(modelBuilder);
            ConfigureFaqEntity(modelBuilder);
            ConfigurePrivacyPolicyEntity(modelBuilder);
            ConfigureSystemLogEntity(modelBuilder);

        }

        #endregion

        #region Entity Configurations

        private void ConfigureIdentityTables(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().ToTable("users");
            modelBuilder.Entity<IdentityRole<string>>().ToTable("roles");
            modelBuilder.Entity<IdentityUserRole<string>>().ToTable("user_roles");
            modelBuilder.Entity<IdentityUserClaim<string>>().ToTable("user_claims");
            modelBuilder.Entity<IdentityUserLogin<string>>().ToTable("user_logins");
            modelBuilder.Entity<IdentityUserToken<string>>().ToTable("user_tokens");
            modelBuilder.Entity<IdentityRoleClaim<string>>().ToTable("role_claims");
        }

        private void ConfigureUserEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");
                entity.HasKey(e => e.Id);

                // Identity properties mapping
                entity.Property(e => e.Id).HasMaxLength(450).IsRequired().ValueGeneratedOnAdd();
                entity.Property(e => e.Email).IsRequired().HasMaxLength(256).HasColumnName("email");
                entity.Property(e => e.NormalizedEmail).HasMaxLength(256).HasColumnName("normalized_email");
                entity.Property(e => e.UserName).IsRequired().HasMaxLength(256).HasColumnName("user_name");
                entity.Property(e => e.NormalizedUserName).HasMaxLength(256).HasColumnName("normalized_user_name");
                entity.Property(e => e.PasswordHash).HasMaxLength(500).HasColumnName("password_hash");
                entity.Property(e => e.SecurityStamp).HasColumnName("security_stamp");
                entity.Property(e => e.ConcurrencyStamp).HasColumnName("concurrency_stamp");
                entity.Property(e => e.PhoneNumber).HasMaxLength(20).HasColumnName("phone_number");
                entity.Property(e => e.PhoneNumberConfirmed).HasColumnName("phone_number_confirmed");
                entity.Property(e => e.TwoFactorEnabled).HasColumnName("two_factor_enabled");
                entity.Property(e => e.LockoutEnd).HasColumnName("lockout_end");
                entity.Property(e => e.LockoutEnabled).HasColumnName("lockout_enabled");
                entity.Property(e => e.AccessFailedCount).HasColumnName("access_failed_count");
                entity.Property(e => e.EmailConfirmed).HasColumnName("email_confirmed");

                // Custom properties
                entity.Property(e => e.UserType).HasConversion<string>().IsRequired();
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.NotificationsEnabled).HasDefaultValue(true);

                // Indexes
                entity.HasIndex(e => e.Email).IsUnique().HasDatabaseName("IX_Users_Email");
                entity.HasIndex(e => e.NormalizedEmail).HasDatabaseName("IX_Users_NormalizedEmail");
                entity.HasIndex(e => e.MobileNumber).IsUnique().HasDatabaseName("IX_Users_MobileNumber");
                entity.HasIndex(e => e.UserType).HasDatabaseName("IX_Users_UserType");
                entity.HasIndex(e => e.IsActive).HasDatabaseName("IX_Users_IsActive");

                // Relationships
                entity.HasOne(u => u.Doctor).WithOne(d => d.User)
                    .HasForeignKey<Doctor>(d => d.UserId).OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(u => u.Patient).WithOne(p => p.User)
                    .HasForeignKey<Patient>(p => p.UserId).OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(u => u.Otps).WithOne(o => o.User)
                    .HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(u => u.Notifications).WithOne(n => n.User)
                    .HasForeignKey(n => n.UserId).OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(u => u.PaymentMethods).WithOne(pm => pm.User)
                    .HasForeignKey(pm => pm.UserId).OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(u => u.SystemLogs).WithOne(sl => sl.User)
                    .HasForeignKey(sl => sl.UserId).OnDelete(DeleteBehavior.SetNull);
            });
        }

        private void ConfigureOtpEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Otp>(entity =>
            {
                entity.ToTable("otps");
                entity.Property(e => e.OtpType).HasConversion<string>();
                entity.Property(e => e.IsUsed).HasDefaultValue(false);

                entity.HasIndex(e => e.UserId).HasDatabaseName("IX_Otps_UserId");
                entity.HasIndex(e => new { e.OtpCode, e.OtpType }).HasDatabaseName("IX_Otps_Code_Type");
                entity.HasIndex(e => e.ExpiresAt).HasDatabaseName("IX_Otps_ExpiresAt");
                entity.HasIndex(e => e.IsUsed).HasDatabaseName("IX_Otps_IsUsed");
            });
        }

        private void ConfigureRefreshTokenEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.ToTable("refresh_tokens");

                entity.HasIndex(e => e.UserId).HasDatabaseName("IX_RefreshTokens_UserId");
                entity.HasIndex(e => e.Token).IsUnique().HasDatabaseName("IX_RefreshTokens_Token");
                entity.HasIndex(e => e.TokenHash).HasDatabaseName("IX_RefreshTokens_TokenHash");
                entity.HasIndex(e => e.ExpiresAt).HasDatabaseName("IX_RefreshTokens_ExpiresAt");
                entity.HasIndex(e => new { e.UserId, e.ExpiresAt }).HasDatabaseName("IX_RefreshTokens_User_Expiry");

                entity.HasOne(rt => rt.User).WithMany()
                    .HasForeignKey(rt => rt.UserId).OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigureDoctorEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.ToTable("doctors");
                entity.HasKey(e => e.UserId);

                entity.Property(e => e.Status).HasConversion<string>();
                entity.Property(e => e.SessionPrice).HasColumnType("decimal(10,2)");

                entity.HasIndex(e => e.UserId)  // هنا بنحدد العمود بس
                      .IsUnique()               // بعدين نحدد إنه فريد
                      .HasDatabaseName("IX_Doctors_UserId");
                entity.HasIndex(e => e.LicenseNumber).IsUnique().HasDatabaseName("IX_Doctors_LicenseNumber");
                entity.HasIndex(e => e.Specialty).HasDatabaseName("IX_Doctors_Specialty");
                entity.HasIndex(e => e.Status).HasDatabaseName("IX_Doctors_Status");
                entity.HasIndex(e => new { e.ClinicLatitude, e.ClinicLongitude }).HasDatabaseName("IX_Doctors_Location");

                entity.HasMany(d => d.Availabilities).WithOne(da => da.Doctor)
                    .HasForeignKey(da => da.DoctorId).OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(d => d.Reviews).WithOne(dr => dr.Doctor)
                    .HasForeignKey(dr => dr.DoctorId).OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(d => d.Bookings).WithOne(b => b.Doctor)
                    .HasForeignKey(b => b.DoctorId).OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(d => d.Payments).WithOne(p => p.Doctor)
                    .HasForeignKey(p => p.DoctorId).OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(d => d.FavoritedBy).WithOne()
                    .HasForeignKey(pf => pf.DoctorId).OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(d => d.Conversations).WithOne(c => c.Doctor)
                    .HasForeignKey(c => c.DoctorId).OnDelete(DeleteBehavior.Restrict);
            });
        }

        private void ConfigureDoctorAvailabilityEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DoctorAvailability>(entity =>
            {
                entity.ToTable("doctor_availabilities");
                entity.Property(e => e.IsAvailable).HasDefaultValue(true);

                entity.HasIndex(e => e.DoctorId).HasDatabaseName("IX_DoctorAvailabilities_DoctorId");
                entity.HasIndex(e => e.AvailableDate).HasDatabaseName("IX_DoctorAvailabilities_Date");
                entity.HasIndex(e => new { e.DoctorId, e.AvailableDate }).HasDatabaseName("IX_DoctorAvailabilities_Doctor_Date");
            });
        }

        private void ConfigureDoctorReviewEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DoctorReview>(entity =>
            {
                entity.ToTable("doctor_reviews");
                entity.Property(e => e.DoctorNotified).HasDefaultValue(false);

                entity.HasIndex(e => e.DoctorId).HasDatabaseName("IX_DoctorReviews_DoctorId");
                entity.HasIndex(e => e.PatientId).HasDatabaseName("IX_DoctorReviews_PatientId");
                entity.HasIndex(e => e.BookingId).IsUnique().HasDatabaseName("IX_DoctorReviews_BookingId");
                entity.HasIndex(e => e.Rating).HasDatabaseName("IX_DoctorReviews_Rating");
            });
        }

        private void ConfigurePatientEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.ToTable("patients");

                entity.HasIndex(e => e.UserId).IsUnique().HasDatabaseName("IX_Patients_UserId");

                entity.HasMany(p => p.Favorites).WithOne()
                    .HasForeignKey(pf => pf.PatientId).OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(p => p.SearchHistories).WithOne(sh => sh.Patient)
                    .HasForeignKey(sh => sh.PatientId).OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(p => p.Bookings).WithOne(b => b.Patient)
                    .HasForeignKey(b => b.PatientId).OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(p => p.DoctorReviews).WithOne(dr => dr.Patient)
                    .HasForeignKey(dr => dr.PatientId).OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(p => p.Payments).WithOne(pay => pay.Patient)
                    .HasForeignKey(pay => pay.PatientId).OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(p => p.Conversations).WithOne(c => c.Patient)
                    .HasForeignKey(c => c.PatientId).OnDelete(DeleteBehavior.Restrict);
            });
        }

        private void ConfigurePatientFavoriteEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PatientFavorite>(entity =>
            {
                entity.ToTable("patient_favorites");

                entity.HasIndex(e => e.PatientId).HasDatabaseName("IX_PatientFavorites_PatientId");
                entity.HasIndex(e => e.DoctorId).HasDatabaseName("IX_PatientFavorites_DoctorId");
                entity.HasIndex(e => new { e.PatientId, e.DoctorId }).IsUnique().HasDatabaseName("IX_PatientFavorites_Patient_Doctor");
            });
        }

        private void ConfigureSearchHistoryEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SearchHistory>(entity =>
            {
                entity.ToTable("search_histories");
                entity.Property(e => e.SearchType).HasConversion<string>();

                entity.HasIndex(e => e.PatientId).HasDatabaseName("IX_SearchHistories_PatientId");
                entity.HasIndex(e => e.SearchType).HasDatabaseName("IX_SearchHistories_SearchType");
                entity.HasIndex(e => e.CreatedAt).HasDatabaseName("IX_SearchHistories_CreatedAt");
            });
        }

        private void ConfigureBookingEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Booking>(entity =>
            {
                entity.ToTable("bookings");

                entity.Property(e => e.PaymentMethod).HasConversion<string>();
                entity.Property(e => e.Status).HasConversion<string>();
                entity.Property(e => e.PaymentStatus).HasConversion<string>();
                entity.Property(e => e.Amount).HasColumnType("decimal(10,2)");

                entity.HasIndex(e => e.PatientId).HasDatabaseName("IX_Bookings_PatientId");
                entity.HasIndex(e => e.DoctorId).HasDatabaseName("IX_Bookings_DoctorId");
                entity.HasIndex(e => e.BookingDatetime).HasDatabaseName("IX_Bookings_BookingDatetime");
                entity.HasIndex(e => e.Status).HasDatabaseName("IX_Bookings_Status");
                entity.HasIndex(e => e.PaymentStatus).HasDatabaseName("IX_Bookings_PaymentStatus");
                entity.HasIndex(e => new { e.DoctorId, e.BookingDatetime }).HasDatabaseName("IX_Bookings_Doctor_DateTime");
                entity.HasIndex(e => new { e.PatientId, e.Status }).HasDatabaseName("IX_Bookings_Patient_Status");

                entity.HasOne(b => b.DoctorReview).WithOne(dr => dr.Booking)
                    .HasForeignKey<DoctorReview>(dr => dr.BookingId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.Payment).WithOne(p => p.Booking)
                    .HasForeignKey<Payment>(p => p.BookingId).OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(b => b.Deposites).WithOne(d => d.Booking)
                    .HasForeignKey(d => d.BookingId).OnDelete(DeleteBehavior.Restrict);
            });
        }

        private void ConfigurePaymentEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.ToTable("payments");

                entity.Property(e => e.PaymentMethod).HasConversion<string>();
                entity.Property(e => e.Status).HasConversion<string>();
                entity.Property(e => e.Amount).HasColumnType("decimal(10,2)");

                entity.HasIndex(e => e.BookingId).IsUnique().HasDatabaseName("IX_Payments_BookingId");
                entity.HasIndex(e => e.PatientId).HasDatabaseName("IX_Payments_PatientId");
                entity.HasIndex(e => e.DoctorId).HasDatabaseName("IX_Payments_DoctorId");
                entity.HasIndex(e => e.TransactionId).HasDatabaseName("IX_Payments_TransactionId");
                entity.HasIndex(e => e.Status).HasDatabaseName("IX_Payments_Status");
            });
        }

        private void ConfigurePaymentMethodEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PaymentMethod>(entity =>
            {
                entity.ToTable("payment_methods");
                entity.Property(e => e.MethodType).HasConversion<string>();
                entity.Property(e => e.IsDefault).HasDefaultValue(false);

                entity.HasIndex(e => e.UserId).HasDatabaseName("IX_PaymentMethods_UserId");
                entity.HasIndex(e => new { e.UserId, e.IsDefault }).HasDatabaseName("IX_PaymentMethods_User_Default");
            });
        }

        private void ConfigureDepositEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Deposit>(entity =>
            {
                entity.ToTable("deposits");
                entity.Property(e => e.Status).HasConversion<string>();

                entity.HasIndex(e => e.BookingId).HasDatabaseName("IX_Deposits_BookingId");
                entity.HasIndex(e => e.RaisedByUserId).HasDatabaseName("IX_Deposits_RaisedByUserId");
                entity.HasIndex(e => e.Status).HasDatabaseName("IX_Deposits_Status");
                entity.HasIndex(e => e.CreatedAt).HasDatabaseName("IX_Deposits_CreatedAt");

                entity.HasOne(d => d.Booking).WithMany(b => b.Deposites)
                    .HasForeignKey(d => d.BookingId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.RaisedByUser).WithMany()
                    .HasForeignKey(d => d.RaisedByUserId).OnDelete(DeleteBehavior.Restrict);
            });
        }

        private void ConfigureConversationEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Conversation>(entity =>
            {
                entity.ToTable("conversations");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.IsDeleted).HasDefaultValue(false);

                entity.HasIndex(e => e.PatientId).HasDatabaseName("IX_Conversations_PatientId");
                entity.HasIndex(e => e.DoctorId).HasDatabaseName("IX_Conversations_DoctorId");
                entity.HasIndex(e => new { e.PatientId, e.DoctorId }).IsUnique().HasDatabaseName("IX_Conversations_Patient_Doctor");
                entity.HasIndex(e => e.IsActive).HasDatabaseName("IX_Conversations_IsActive");
                entity.HasIndex(e => e.LastMessageAt).HasDatabaseName("IX_Conversations_LastMessageAt");

                entity.HasMany(c => c.Messages).WithOne(m => m.Conversation)
                    .HasForeignKey(m => m.ConversationId).OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigureMessageEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Message>(entity =>
            {
                entity.ToTable("messages");

                entity.Property(e => e.MessageType).HasConversion<string>().HasDefaultValue(MessageType.Text);
                entity.Property(e => e.IsRead).HasDefaultValue(false);
                entity.Property(e => e.IsFavorite).HasDefaultValue(false);

                entity.HasIndex(e => e.ConversationId).HasDatabaseName("IX_Messages_ConversationId");
                entity.HasIndex(e => e.SenderId).HasDatabaseName("IX_Messages_SenderId");
                entity.HasIndex(e => e.ReceiverId).HasDatabaseName("IX_Messages_ReceiverId");
                entity.HasIndex(e => e.IsRead).HasDatabaseName("IX_Messages_IsRead");
                entity.HasIndex(e => e.CreatedAt).HasDatabaseName("IX_Messages_CreatedAt");
                entity.HasIndex(e => new { e.ConversationId, e.CreatedAt }).HasDatabaseName("IX_Messages_Conversation_CreatedAt");
            });
        }

        private void ConfigureNotificationEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.ToTable("notifications");
                entity.Property(e => e.NotificationType).HasConversion<string>();
                entity.Property(e => e.IsRead).HasDefaultValue(false);

                entity.HasIndex(e => e.UserId).HasDatabaseName("IX_Notifications_UserId");
                entity.HasIndex(e => e.IsRead).HasDatabaseName("IX_Notifications_IsRead");
                entity.HasIndex(e => e.NotificationType).HasDatabaseName("IX_Notifications_Type");
                entity.HasIndex(e => new { e.UserId, e.IsRead }).HasDatabaseName("IX_Notifications_User_IsRead");
            });
        }

        private void ConfigureFaqEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Faq>(entity =>
            {
                entity.ToTable("faqs");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.Order).HasDefaultValue(0);

                entity.HasIndex(e => e.IsActive).HasDatabaseName("IX_Faqs_IsActive");
                entity.HasIndex(e => e.Order).HasDatabaseName("IX_Faqs_Order");
            });
        }

        private void ConfigurePrivacyPolicyEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PrivacyPolicy>(entity =>
            {
                entity.ToTable("privacy_policies");
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                entity.HasIndex(e => e.Version).IsUnique().HasDatabaseName("IX_PrivacyPolicies_Version");
                entity.HasIndex(e => e.IsActive).HasDatabaseName("IX_PrivacyPolicies_IsActive");
                entity.HasIndex(e => e.EffectiveDate).HasDatabaseName("IX_PrivacyPolicies_EffectiveDate");
            });
        }

        private void ConfigureSystemLogEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SystemLog>(entity =>
            {
                entity.ToTable("system_logs");
                entity.Property(e => e.EventType).HasConversion<string>();

                entity.HasIndex(e => e.UserId).HasDatabaseName("IX_SystemLogs_UserId");
                entity.HasIndex(e => e.EventType).HasDatabaseName("IX_SystemLogs_EventType");
                entity.HasIndex(e => e.CreatedAt).HasDatabaseName("IX_SystemLogs_CreatedAt");
                entity.HasIndex(e => e.IpAddress).HasDatabaseName("IX_SystemLogs_IpAddress");
                entity.HasIndex(e => new { e.UserId, e.CreatedAt }).HasDatabaseName("IX_SystemLogs_User_CreatedAt");
            });
        }

        #endregion

        #region Override Methods

        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is BaseEntity &&
                           (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in entries)
            {
                var entity = (BaseEntity)entry.Entity;

                if (entry.State == EntityState.Added)
                {
                    entity.CreatedAt = DateTime.UtcNow;
                }

                if (entity is AuditableEntity auditableEntity)
                {
                    auditableEntity.UpdatedAt = DateTime.UtcNow;
                }
            }
        }

        public void SoftDelete<T>(T entity) where T : SoftDeletableEntity
        {
            entity.DeletedAt = DateTime.UtcNow;
            Entry(entity).State = EntityState.Modified;
        }

        public void Restore<T>(T entity) where T : SoftDeletableEntity
        {
            entity.DeletedAt = null;
            Entry(entity).State = EntityState.Modified;
        }

        #endregion
    }
}