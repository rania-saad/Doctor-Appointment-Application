//using DoctorAppointment.Domain.Enum;
//using DoctorAppointment.Domain.Models;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.DependencyInjection;
//using Serilog;

//namespace DoctorAppointment.Infrastructure.Data
//{
//    /// <summary>
//    /// Comprehensive database seeder with realistic test data
//    /// Seeds all entities with proper relationships and business logic
//    /// </summary>
//    public static class DatabaseSeeder
//    {
//        private static readonly Random _random = new Random();
//        private static readonly DateTime _baseDate = DateTime.UtcNow;

//        /// <summary>
//        /// Seeds all database tables with test data
//        /// Call this method after database migration
//        /// </summary>
//        public static async Task SeedAllDataAsync(IServiceProvider serviceProvider)
//        {
//            Log.Information("🌱 Starting comprehensive database seeding...");

//            var context = serviceProvider.GetRequiredService<HealthcareDbContext>();
//            var userManager = serviceProvider.GetRequiredService<UserManager<User>>();
//            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole<string>>>();

//            try
//            {
//                // Ensure database is created
//                await context.Database.MigrateAsync();

//                // Check if data already exists
//                if (await context.Users.AnyAsync())
//                {
//                    Log.Information("⚠️ Database already contains data. Skipping seed.");
//                    return;
//                }

//                // ═══════════════════════════════════════════════════════
//                // STEP 1: Seed Roles
//                // ═══════════════════════════════════════════════════════
//                await SeedRolesAsync(roleManager);

//                // ═══════════════════════════════════════════════════════
//                // STEP 2: Seed Users (Patients, Doctors, Admins, Helpers)
//                // ═══════════════════════════════════════════════════════
//                var (patients, doctors, admins, helpers) = await SeedUsersAsync(userManager);

//                // ═══════════════════════════════════════════════════════
//                // STEP 3: Seed Patient Entities
//                // ═══════════════════════════════════════════════════════
//                var patientEntities = await SeedPatientsAsync(context, patients);

//                // ═══════════════════════════════════════════════════════
//                // STEP 4: Seed Doctor Entities
//                // ═══════════════════════════════════════════════════════
//                var doctorEntities = await SeedDoctorsAsync(context, doctors);

//                // ═══════════════════════════════════════════════════════
//                // STEP 6: Seed Doctor Availability Schedules
//                // ═══════════════════════════════════════════════════════
//                await SeedDoctorAvailabilityAsync(context, doctorEntities);

//                // ═══════════════════════════════════════════════════════
//                // STEP 7: Seed Bookings
//                // ═══════════════════════════════════════════════════════
//                var bookings = await SeedBookingsAsync(context, patientEntities, doctorEntities);

//                // ═══════════════════════════════════════════════════════
//                // STEP 8: Seed Payments
//                // ═══════════════════════════════════════════════════════
//                await SeedPaymentsAsync(context, bookings, patientEntities, doctorEntities);

//                // ═══════════════════════════════════════════════════════
//                // STEP 9: Seed Doctor Reviews
//                // ═══════════════════════════════════════════════════════
//                await SeedDoctorReviewsAsync(context, bookings);

//                // ═══════════════════════════════════════════════════════
//                // STEP 10: Seed Patient Favorites
//                // ═══════════════════════════════════════════════════════
//                await SeedPatientFavoritesAsync(context, patientEntities, doctorEntities);

//                // ═══════════════════════════════════════════════════════
//                // STEP 11: Seed Search History
//                // ═══════════════════════════════════════════════════════
//                await SeedSearchHistoryAsync(context, patientEntities);

//                // ═══════════════════════════════════════════════════════
//                // STEP 12: Seed Payment Methods
//                // ═══════════════════════════════════════════════════════
//                await SeedPaymentMethodsAsync(context, patients);

//                // ═══════════════════════════════════════════════════════
//                // STEP 13: Seed Notifications
//                // ═══════════════════════════════════════════════════════
//                await SeedNotificationsAsync(context, patients, doctors);

//                // ═══════════════════════════════════════════════════════
//                // STEP 14: Seed OTPs
//                // ═══════════════════════════════════════════════════════
//                await SeedOtpsAsync(context, patients, doctors);

//                // ═══════════════════════════════════════════════════════
//                // STEP 15: Seed Deposits (Disputes)
//                // ═══════════════════════════════════════════════════════
//                await SeedDepositsAsync(context, bookings, patients);

//                // ═══════════════════════════════════════════════════════
//                // STEP 16: Seed FAQs
//                // ═══════════════════════════════════════════════════════
//                await SeedFaqsAsync(context);

//                // ═══════════════════════════════════════════════════════
//                // STEP 17: Seed Privacy Policy
//                // ═══════════════════════════════════════════════════════
//                await SeedPrivacyPoliciesAsync(context);

//                Log.Information("✅ Database seeding completed successfully!");
//            }
//            catch (Exception ex)
//            {
//                Log.Error(ex, "💥 Error during database seeding");
//                throw;
//            }
//        }

//        #region Role Seeding

//        private static async Task SeedRolesAsync(RoleManager<IdentityRole<string>> roleManager)
//        {
//            string[] roleNames = { "Admin", "Doctor", "Patient", "Helper" };

//            foreach (var roleName in roleNames)
//            {
//                var roleExist = await roleManager.RoleExistsAsync(roleName);
//                if (!roleExist)
//                {
//                    // ✅ Set the Id explicitly when using string keys
//                    var role = new IdentityRole<string>
//                    {
//                        Id = Guid.NewGuid().ToString(),
//                        Name = roleName,
//                        NormalizedName = roleName.ToUpper()
//                    };

//                    await roleManager.CreateAsync(role);
//                }
//            }
//        }

//        #endregion

//        #region User Seeding

//        private static async Task<(List<User> patients, List<User> doctors, List<User> admins, List<User> helpers)>
//            SeedUsersAsync(UserManager<User> userManager)
//        {
//            Log.Information("👥 Seeding users...");

//            var patients = new List<User>();
//            var doctors = new List<User>();
//            var admins = new List<User>();
//            var helpers = new List<User>();

//            // Patient names
//            var patientNames = new[]
//            {
//                "Ahmed Hassan", "Fatima Mohamed", "Omar Ali", "Layla Ibrahim",
//                "Youssef Mahmoud", "Nour Ahmed", "Karim Sayed", "Salma Khaled",
//                "Mohamed Tarek", "Hana Mostafa", "Ali Abdallah", "Mariam Youssef",
//                "Hassan Omar", "Dina Fathy", "Amr Sherif", "Rana Adel",
//                "Mahmoud Samir", "Noha Hassan", "Tarek Ahmed", "Yasmin Said"
//            };

//            // Create 20 Patients
//            for (int i = 0; i < 20; i++)
//            {
//                var user = new User
//                {
//                    // ✅ DO NOT set Id - let Identity generate it
//                    Id = Guid.NewGuid().ToString(),
//                    UserName = $"patient{i + 1}@example.com",
//                    Email = $"patient{i + 1}@example.com",
//                    MobileNumber = $"+2010{1000 + i:D4}{_random.Next(1000, 9999)}",
//                    Name = patientNames[i],
//                    Birthdate = DateTime.UtcNow.AddYears(-_random.Next(20, 60)),
//                    Latitude = 30.0444 + (_random.NextDouble() - 0.5) * 0.5,
//                    Longitude = 31.2357 + (_random.NextDouble() - 0.5) * 0.5,
//                    UserType = UserType.Patient,
//                    IsActive = true,
//                    NotificationsEnabled = true,
//                    EmailConfirmed = true,
//                    EmailVerifiedAt = DateTime.UtcNow.AddDays(-_random.Next(30, 180)),
//                    ProfilePhoto = $"https://ui-avatars.com/api/?name={Uri.EscapeDataString(patientNames[i])}&size=200&background=random&color=fff"
//                };

//                var result = await userManager.CreateAsync(user, "Patient@123");
//                if (result.Succeeded)
//                {
//                    await userManager.AddToRoleAsync(user, "Patient");
//                    patients.Add(user);
//                }
//                else
//                {
//                    Log.Warning("Failed to create patient {Index}: {Errors}", i + 1,
//                        string.Join(", ", result.Errors.Select(e => e.Description)));
//                }
//            }

//            Log.Information($"✅ Created {patients.Count} patient users");

//            // Doctor specialties and names
//            var doctorData = new[]
//            {
//                ("Dr. Amr Selim", "Cardiology"), ("Dr. Mona Nabil", "Dermatology"),
//                ("Dr. Khaled Farouk", "Pediatrics"), ("Dr. Eman Rashad", "Orthopedics"),
//                ("Dr. Hossam Helmy", "Neurology"), ("Dr. Dalia Fouad", "Psychiatry"),
//                ("Dr. Tamer Essam", "Ophthalmology"), ("Dr. Rania Kamal", "Gynecology"),
//                ("Dr. Wael Zakaria", "ENT"), ("Dr. Heba Gamal", "Dentistry"),
//                ("Dr. Sherif Nasser", "Urology"), ("Dr. Noura Farid", "Endocrinology"),
//                ("Dr. Ayman Saad", "Gastroenterology"), ("Dr. Laila Aziz", "Rheumatology"),
//                ("Dr. Hatem Soliman", "Pulmonology"), ("Dr. Nadia Hamdy", "Oncology"),
//                ("Dr. Medhat Karim", "Nephrology"), ("Dr. Somaya Zaki", "Radiology"),
//                ("Dr. Ashraf Magdy", "Anesthesiology"), ("Dr. Hend Raafat", "General Surgery")
//            };

//            // Create 20 Doctors
//            int doctorCount = Math.Min(20, doctorData.Length);
//            for (int i = 0; i < doctorCount; i++)
//            {
//                var user = new User
//                {
//                    // ✅ DO NOT set Id - let Identity generate it
//                    Id = Guid.NewGuid().ToString(),
//                    UserName = $"doctor{i + 1}@example.com",
//                    Email = $"doctor{i + 1}@example.com",
//                    MobileNumber = $"+2011{2000 + i:D4}{_random.Next(1000, 9999)}",
//                    Name = doctorData[i].Item1,
//                    Birthdate = DateTime.UtcNow.AddYears(-_random.Next(30, 55)),
//                    Latitude = 30.0444 + (_random.NextDouble() - 0.5) * 0.5,
//                    Longitude = 31.2357 + (_random.NextDouble() - 0.5) * 0.5,
//                    UserType = UserType.Doctor,
//                    IsActive = true,
//                    NotificationsEnabled = true,
//                    EmailConfirmed = true,
//                    EmailVerifiedAt = DateTime.UtcNow.AddDays(-_random.Next(60, 365)),
//                    ProfilePhoto = $"https://ui-avatars.com/api/?name={Uri.EscapeDataString(doctorData[i].Item1)}&size=200&background=0D47A1&color=fff"
//                };

//                var result = await userManager.CreateAsync(user, "Doctor@123");
//                if (result.Succeeded)
//                {
//                    await userManager.AddToRoleAsync(user, "Doctor");
//                    doctors.Add(user);
//                }
//                else
//                {
//                    Log.Warning("Failed to create doctor {Index}: {Errors}", i + 1,
//                        string.Join(", ", result.Errors.Select(e => e.Description)));
//                }
//            }

//            Log.Information($"✅ Created {doctors.Count} doctor users");

//            // Create 3 Admins
//            var adminNames = new[] { "Admin Mohamed", "Admin Sara", "Admin Karim" };
//            for (int i = 0; i < 3; i++)
//            {
//                var user = new User
//                {
//                    // ✅ DO NOT set Id - let Identity generate it
//                    Id = Guid.NewGuid().ToString(),
//                    UserName = $"admin{i + 1}@example.com",
//                    Email = $"admin{i + 1}@example.com",
//                    MobileNumber = $"+2012{3000 + i:D4}{_random.Next(1000, 9999)}",
//                    Name = adminNames[i],
//                    Birthdate = DateTime.UtcNow.AddYears(-_random.Next(25, 45)),
//                    UserType = UserType.Admin,
//                    IsActive = true,
//                    NotificationsEnabled = true,
//                    EmailConfirmed = true,
//                    EmailVerifiedAt = DateTime.UtcNow.AddDays(-365),
//                    ProfilePhoto = $"https://ui-avatars.com/api/?name={Uri.EscapeDataString(adminNames[i])}&size=200&background=D32F2F&color=fff"
//                };

//                var result = await userManager.CreateAsync(user, "Admin@123");
//                if (result.Succeeded)
//                {
//                    await userManager.AddToRoleAsync(user, "Admin");
//                    admins.Add(user);
//                }
//                else
//                {
//                    Log.Warning("Failed to create admin {Index}: {Errors}", i + 1,
//                        string.Join(", ", result.Errors.Select(e => e.Description)));
//                }
//            }

//            // Create 2 Helpers
//            var helperNames = new[] { "Helper Ahmed", "Helper Fatima" };
//            for (int i = 0; i < 2; i++)
//            {
//                var user = new User
//                {
//                    // ✅ DO NOT set Id - let Identity generate it
//                    Id = Guid.NewGuid().ToString(),
//                    UserName = $"helper{i + 1}@example.com",
//                    Email = $"helper{i + 1}@example.com",
//                    MobileNumber = $"+2015{4000 + i:D4}{_random.Next(1000, 9999)}",
//                    Name = helperNames[i],
//                    Birthdate = DateTime.UtcNow.AddYears(-_random.Next(22, 35)),
//                    UserType = UserType.Helper,
//                    IsActive = true,
//                    NotificationsEnabled = true,
//                    EmailConfirmed = true,
//                    EmailVerifiedAt = DateTime.UtcNow.AddDays(-180),
//                    ProfilePhoto = $"https://ui-avatars.com/api/?name={Uri.EscapeDataString(helperNames[i])}&size=200&background=388E3C&color=fff"
//                };

//                var result = await userManager.CreateAsync(user, "Helper@123");
//                if (result.Succeeded)
//                {
//                    await userManager.AddToRoleAsync(user, "Helper");
//                    helpers.Add(user);
//                }
//                else
//                {
//                    Log.Warning("Failed to create helper {Index}: {Errors}", i + 1,
//                        string.Join(", ", result.Errors.Select(e => e.Description)));
//                }
//            }

//            Log.Information("✅ Created {PatientCount} patients, {DoctorCount} doctors, {AdminCount} admins, {HelperCount} helpers",
//                patients.Count, doctors.Count, admins.Count, helpers.Count);

//            return (patients, doctors, admins, helpers);
//        }

//        #endregion

//        #region Patient Seeding

//        private static async Task<List<Patient>> SeedPatientsAsync(HealthcareDbContext context, List<User> patientUsers)
//        {
//            Log.Information("🏥 Seeding patient entities...");

//            var patients = new List<Patient>();

//            foreach (var user in patientUsers)
//            {
//                var patient = new Patient
//                {
//                    UserId = user.Id,
//                    CreatedAt = DateTime.UtcNow.AddDays(-_random.Next(180, 365)),
//                    UpdatedAt = DateTime.UtcNow.AddDays(-_random.Next(1, 30))
//                };
//                patients.Add(patient);
//            }

//            await context.Patients.AddRangeAsync(patients);
//            await context.SaveChangesAsync();

//            Log.Information("✅ Created {Count} patient entities", patients.Count);
//            return patients;
//        }

//        #endregion

//        #region Doctor Seeding

//        private static async Task<List<Doctor>> SeedDoctorsAsync(HealthcareDbContext context, List<User> doctorUsers)
//        {
//            Log.Information("👨‍⚕️ Seeding doctor entities...");

//            var doctors = new List<Doctor>();
//            var specialties = new[]
//            {
//                "Cardiology", "Dermatology", "Pediatrics", "Orthopedics", "Neurology",
//                "Psychiatry", "Ophthalmology", "Gynecology", "ENT", "Dentistry",
//                "Urology", "Endocrinology", "Gastroenterology", "Rheumatology", "Pulmonology",
//                "Oncology", "Nephrology", "Radiology", "Anesthesiology", "General Surgery"
//            };

//            var clinicAreas = new[]
//            {
//                "Zamalek", "Maadi", "Nasr City", "Heliopolis", "Dokki",
//                "Mohandessin", "6th October", "New Cairo", "Sheikh Zayed", "Giza"
//            };

//            for (int i = 0; i < doctorUsers.Count; i++)
//            {
//                var user = doctorUsers[i];
//                var tempPassword = $"TempDoc{i + 1}@{DateTime.UtcNow.Year}";

//                var doctor = new Doctor
//                {
//                    UserId = user.Id,
//                    Specialty = specialties[i % specialties.Length],
//                    LicenseNumber = $"EG-MED-{100000 + i}",
//                    Bio = $"Experienced {specialties[i % specialties.Length]} specialist with over {_random.Next(5, 20)} years of practice. Board certified and dedicated to patient care.",
//                    ClinicAddress = $"{_random.Next(1, 100)} {clinicAreas[i % clinicAreas.Length]}, Cairo, Egypt",
//                    ClinicLatitude = 30.0444 + (_random.NextDouble() - 0.5) * 0.5,
//                    ClinicLongitude = 31.2357 + (_random.NextDouble() - 0.5) * 0.5,
//                    SessionPrice = _random.Next(15, 50) * 10,
//                    TemporaryPassword = tempPassword,
//                    Status = DoctorStatus.Approved,
//                    PasswordChanged = true,
//                    ApprovedAt = DateTime.UtcNow.AddDays(-_random.Next(60, 365)),
//                    CreatedAt = DateTime.UtcNow.AddDays(-_random.Next(180, 730)),
//                    UpdatedAt = DateTime.UtcNow.AddDays(-_random.Next(1, 30))
//                };
//                doctors.Add(doctor);
//            }

//            await context.Doctors.AddRangeAsync(doctors);
//            await context.SaveChangesAsync();

//            Log.Information("✅ Created {Count} doctor entities", doctors.Count);
//            return doctors;
//        }

//        #endregion

//        #region Doctor Availability Seeding

//        private static async Task SeedDoctorAvailabilityAsync(HealthcareDbContext context, List<Doctor> doctors)
//        {
//            Log.Information("📅 Seeding doctor availability schedules...");

//            var availabilities = new List<DoctorAvailability>();

//            foreach (var doctor in doctors)
//            {
//                for (int day = 0; day < 30; day++)
//                {
//                    var date = DateTime.UtcNow.Date.AddDays(day);

//                    if (_random.Next(0, 100) < 20) continue;

//                    if (_random.Next(0, 100) < 70)
//                    {
//                        availabilities.Add(new DoctorAvailability
//                        {
//                            DoctorId = doctor.Id,
//                            AvailableDate = date,
//                            StartTime = new TimeSpan(8, 0, 0),
//                            EndTime = new TimeSpan(13, 0, 0),
//                            IsAvailable = true,
//                            CreatedAt = DateTime.UtcNow.AddDays(-15),
//                            UpdatedAt = DateTime.UtcNow.AddDays(-1)
//                        });
//                    }

//                    if (_random.Next(0, 100) < 80)
//                    {
//                        availabilities.Add(new DoctorAvailability
//                        {
//                            DoctorId = doctor.Id,
//                            AvailableDate = date,
//                            StartTime = new TimeSpan(16, 0, 0),
//                            EndTime = new TimeSpan(20, 0, 0),
//                            IsAvailable = true,
//                            CreatedAt = DateTime.UtcNow.AddDays(-15),
//                            UpdatedAt = DateTime.UtcNow.AddDays(-1)
//                        });
//                    }
//                }
//            }

//            await context.DoctorAvailabilities.AddRangeAsync(availabilities);
//            await context.SaveChangesAsync();

//            Log.Information("✅ Created {Count} availability slots", availabilities.Count);
//        }

//        #endregion

//        #region Booking Seeding

//        private static async Task<List<Booking>> SeedBookingsAsync(
//            HealthcareDbContext context,
//            List<Patient> patients,
//            List<Doctor> doctors)
//        {
//            Log.Information("📋 Seeding bookings...");

//            var bookings = new List<Booking>();
//            var statuses = new[] { BookingStatus.Pending, BookingStatus.Confirmed, BookingStatus.Completed, BookingStatus.Cancelled };
//            var paymentMethods = new[] { PaymentMethodType.Cash, PaymentMethodType.CreditCard, PaymentMethodType.Paypal };

//            for (int i = 0; i < 100; i++)
//            {
//                var patient = patients[_random.Next(patients.Count)];
//                var doctor = doctors[_random.Next(doctors.Count)];
//                var daysOffset = _random.Next(-60, 30);
//                var bookingDate = DateTime.UtcNow.Date.AddDays(daysOffset);
//                var hour = _random.Next(8, 20);
//                var minute = _random.Next(0, 2) * 30;
//                var bookingDateTime = bookingDate.AddHours(hour).AddMinutes(minute);

//                BookingStatus status;
//                if (daysOffset < -5)
//                    status = _random.Next(0, 100) < 80 ? BookingStatus.Completed : BookingStatus.Cancelled;
//                else if (daysOffset < 0)
//                    status = _random.Next(0, 100) < 70 ? BookingStatus.Confirmed : BookingStatus.Pending;
//                else
//                    status = _random.Next(0, 100) < 60 ? BookingStatus.Confirmed : BookingStatus.Pending;

//                var booking = new Booking
//                {
//                    PatientId = patient.Id,
//                    DoctorId = doctor.Id,
//                    BookingDatetime = bookingDateTime,
//                    Status = status,
//                    PaymentStatus = status == BookingStatus.Completed ? PaymentStatus.Paid :
//                                   status == BookingStatus.Cancelled ? PaymentStatus.Refunded : PaymentStatus.Pending,
//                    PaymentMethod = paymentMethods[_random.Next(paymentMethods.Length)],
//                    Amount = doctor.SessionPrice,
//                    PaymentTransactionId = status == BookingStatus.Completed ? $"TXN-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}" : null,
//                    CancellationReason = status == BookingStatus.Cancelled ? "Patient requested cancellation" : null,
//                    ConfirmedAt = status != BookingStatus.Pending ? bookingDateTime.AddHours(-48) : null,
//                    CancelledAt = status == BookingStatus.Cancelled ? bookingDateTime.AddHours(-24) : null,
//                    CompletedAt = status == BookingStatus.Completed ? bookingDateTime.AddHours(1) : null,
//                    CreatedAt = bookingDateTime.AddDays(-3),
//                    UpdatedAt = DateTime.UtcNow.AddDays(-_random.Next(0, 3))
//                };

//                bookings.Add(booking);
//            }

//            await context.Bookings.AddRangeAsync(bookings);
//            await context.SaveChangesAsync();

//            Log.Information("✅ Created {Count} bookings", bookings.Count);
//            return bookings;
//        }

//        #endregion

//        #region Payment Seeding

//        private static async Task SeedPaymentsAsync(
//            HealthcareDbContext context,
//            List<Booking> bookings,
//            List<Patient> patients,
//            List<Doctor> doctors)
//        {
//            Log.Information("💳 Seeding payments...");

//            var payments = new List<Payment>();

//            foreach (var booking in bookings.Where(b => b.Status == BookingStatus.Completed ||
//                                                       (b.Status == BookingStatus.Confirmed && _random.Next(0, 100) < 30)))
//            {
//                var payment = new Payment
//                {
//                    BookingId = booking.Id,
//                    PatientId = booking.PatientId,
//                    DoctorId = booking.DoctorId,
//                    Amount = booking.Amount,
//                    PaymentMethod = booking.PaymentMethod ?? PaymentMethodType.Cash,
//                    Status = booking.Status == BookingStatus.Completed ? PaymentStatus.Paid : PaymentStatus.Pending,
//                    TransactionId = booking.PaymentTransactionId ?? $"TXN-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}",
//                    PaymentDetails = $"Payment for booking #{booking.Id}",
//                    ProcessedAt = booking.Status == BookingStatus.Completed ? booking.CompletedAt : null,
//                    CreatedAt = booking.CreatedAt.AddHours(1),
//                    UpdatedAt = DateTime.UtcNow.AddDays(-_random.Next(0, 2))
//                };
//                payments.Add(payment);
//            }

//            await context.Payments.AddRangeAsync(payments);
//            await context.SaveChangesAsync();

//            Log.Information("✅ Created {Count} payments", payments.Count);
//        }

//        #endregion

//        #region Doctor Review Seeding

//        private static async Task SeedDoctorReviewsAsync(HealthcareDbContext context, List<Booking> bookings)
//        {
//            Log.Information("⭐ Seeding doctor reviews...");

//            var reviews = new List<DoctorReview>();
//            var comments = new[]
//            {
//                "Excellent doctor! Very professional and caring.",
//                "Great experience. Highly recommended.",
//                "Very knowledgeable and patient. Explained everything clearly.",
//                "Good doctor but waiting time was long.",
//                "Professional and thorough examination.",
//                "Friendly staff and clean clinic.",
//                "Helped me with my condition. Thank you!",
//                "Quick and efficient service.",
//                "Very satisfied with the treatment.",
//                "Would definitely visit again."
//            };

//            foreach (var booking in bookings.Where(b => b.Status == BookingStatus.Completed))
//            {
//                if (_random.Next(0, 100) < 70)
//                {
//                    var review = new DoctorReview
//                    {
//                        DoctorId = booking.DoctorId,
//                        PatientId = booking.PatientId,
//                        BookingId = booking.Id,
//                        Rating = _random.Next(3, 6),
//                        Comment = comments[_random.Next(comments.Length)],
//                        DoctorNotified = _random.Next(0, 100) < 80,
//                        CreatedAt = booking.CompletedAt!.Value.AddHours(_random.Next(1, 48)),
//                        UpdatedAt = DateTime.UtcNow.AddDays(-_random.Next(0, 5))
//                    };
//                    reviews.Add(review);
//                }
//            }

//            await context.DoctorReviews.AddRangeAsync(reviews);
//            await context.SaveChangesAsync();

//            Log.Information("✅ Created {Count} doctor reviews", reviews.Count);
//        }

//        #endregion

//        #region Patient Favorites Seeding

//        private static async Task SeedPatientFavoritesAsync(
//            HealthcareDbContext context,
//            List<Patient> patients,
//            List<Doctor> doctors)
//        {
//            Log.Information("❤️ Seeding patient favorites...");

//            var favorites = new List<PatientFavorite>();

//            foreach (var patient in patients)
//            {
//                var favoriteCount = _random.Next(0, 6);
//                var favoriteDoctors = doctors.OrderBy(x => Guid.NewGuid()).Take(favoriteCount);

//                foreach (var doctor in favoriteDoctors)
//                {
//                    favorites.Add(new PatientFavorite
//                    {
//                        PatientId = patient.Id,
//                        DoctorId = doctor.Id,
//                        CreatedAt = DateTime.UtcNow.AddDays(-_random.Next(1, 180))
//                    });
//                }
//            }

//            await context.PatientFavorites.AddRangeAsync(favorites);
//            await context.SaveChangesAsync();

//            Log.Information("✅ Created {Count} patient favorites", favorites.Count);
//        }

//        #endregion

//        #region Search History Seeding

//        private static async Task SeedSearchHistoryAsync(HealthcareDbContext context, List<Patient> patients)
//        {
//            Log.Information("🔍 Seeding search history...");

//            var searchHistory = new List<SearchHistory>();
//            var searchQueries = new[]
//            {
//                "Cardiology", "Dermatology", "Pediatrics", "Orthopedics",
//                "Dentist near me", "Eye doctor", "General practitioner",
//                "Psychiatrist", "ENT specialist", "Gynecologist"
//            };
//            var searchTypes = new[] { SearchType.Specialty, SearchType.Name, SearchType.Location };

//            foreach (var patient in patients)
//            {
//                var searchCount = _random.Next(3, 11);
//                for (int i = 0; i < searchCount; i++)
//                {
//                    searchHistory.Add(new SearchHistory
//                    {
//                        PatientId = patient.Id,
//                        SearchQuery = searchQueries[_random.Next(searchQueries.Length)],
//                        SearchType = searchTypes[_random.Next(searchTypes.Length)],
//                        SearchLatitude = 30.0444 + (_random.NextDouble() - 0.5) * 0.5,
//                        SearchLongitude = 31.2357 + (_random.NextDouble() - 0.5) * 0.5,
//                        CreatedAt = DateTime.UtcNow.AddDays(-_random.Next(1, 90))
//                    });
//                }
//            }

//            await context.SearchHistories.AddRangeAsync(searchHistory);
//            await context.SaveChangesAsync();

//            Log.Information("✅ Created {Count} search history records", searchHistory.Count);
//        }

//        #endregion

//        #region Payment Methods Seeding

//        private static async Task SeedPaymentMethodsAsync(HealthcareDbContext context, List<User> patients)
//        {
//            Log.Information("💳 Seeding payment methods...");

//            var paymentMethods = new List<PaymentMethod>();

//            foreach (var patient in patients.Where(p => _random.Next(0, 100) < 70))
//            {
//                paymentMethods.Add(new PaymentMethod
//                {
//                    UserId = patient.Id,
//                    MethodType = PaymentMethodType.Cash,
//                    MethodDetails = "Cash payment at clinic",
//                    IsDefault = true,
//                    CreatedAt = DateTime.UtcNow.AddDays(-_random.Next(30, 180)),
//                    UpdatedAt = DateTime.UtcNow.AddDays(-_random.Next(1, 30))
//                });

//                if (_random.Next(0, 100) < 50)
//                {
//                    paymentMethods.Add(new PaymentMethod
//                    {
//                        UserId = patient.Id,
//                        MethodType = PaymentMethodType.CreditCard,
//                        MethodDetails = $"Visa ending in {_random.Next(1000, 9999)}",
//                        IsDefault = false,
//                        CreatedAt = DateTime.UtcNow.AddDays(-_random.Next(30, 180)),
//                        UpdatedAt = DateTime.UtcNow.AddDays(-_random.Next(1, 30))
//                    });
//                }

//                if (_random.Next(0, 100) < 30)
//                {
//                    paymentMethods.Add(new PaymentMethod
//                    {
//                        UserId = patient.Id,
//                        MethodType = PaymentMethodType.Paypal,
//                        MethodDetails = $"PayPal account: {patient.Email}",
//                        IsDefault = false,
//                        CreatedAt = DateTime.UtcNow.AddDays(-_random.Next(30, 180)),
//                        UpdatedAt = DateTime.UtcNow.AddDays(-_random.Next(1, 30))
//                    });
//                }
//            }

//            await context.PaymentMethods.AddRangeAsync(paymentMethods);
//            await context.SaveChangesAsync();

//            Log.Information("✅ Created {Count} payment methods", paymentMethods.Count);
//        }

//        #endregion

//        #region Notification Seeding

//        private static async Task SeedNotificationsAsync(
//            HealthcareDbContext context,
//            List<User> patients,
//            List<User> doctors)
//        {
//            Log.Information("🔔 Seeding notifications...");

//            var notifications = new List<Notification>();
//            var notificationTypes = new[]
//            {
//                NotificationType.Booking,
//                NotificationType.Booking,
//                NotificationType.Booking,
//                NotificationType.Payment,
//                NotificationType.Review
//            };

//            var messages = new Dictionary<NotificationType, List<(string title, string message)>>
//            {
//                { NotificationType.Booking, new List<(string, string)>
//                    {
//                        ("Booking Confirmed", "Your appointment has been confirmed"),
//                        ("Appointment Reminder", "You have an appointment tomorrow"),
//                        ("Booking Cancelled", "Your appointment has been cancelled")
//                    }
//                },
//                { NotificationType.Payment, new List<(string, string)>
//                    {
//                        ("Payment Received", "Payment received successfully"),
//                        ("Payment Pending", "Payment is pending")
//                    }
//                },
//                { NotificationType.Review, new List<(string, string)>
//                    {
//                        ("New Review", "You received a new review")
//                    }
//                }
//            };

//            foreach (var patient in patients)
//            {
//                var count = _random.Next(5, 16);
//                for (int i = 0; i < count; i++)
//                {
//                    var type = notificationTypes[_random.Next(notificationTypes.Length)];
//                    var messageList = messages[type];
//                    var (title, message) = messageList[_random.Next(messageList.Count)];

//                    notifications.Add(new Notification
//                    {
//                        UserId = patient.Id,
//                        NotificationType = type,
//                        Title = title,
//                        Message = message,
//                        IsRead = _random.Next(0, 100) < 60,
//                        ReadAt = _random.Next(0, 100) < 60 ? DateTime.UtcNow.AddDays(-_random.Next(1, 30)) : null,
//                        CreatedAt = DateTime.UtcNow.AddDays(-_random.Next(1, 60))
//                    });
//                }
//            }

//            foreach (var doctor in doctors)
//            {
//                var count = _random.Next(10, 21);
//                for (int i = 0; i < count; i++)
//                {
//                    var type = notificationTypes[_random.Next(notificationTypes.Length)];
//                    var messageList = messages[type];
//                    var (title, message) = messageList[_random.Next(messageList.Count)];

//                    notifications.Add(new Notification
//                    {
//                        UserId = doctor.Id,
//                        NotificationType = type,
//                        Title = title,
//                        Message = message,
//                        IsRead = _random.Next(0, 100) < 70,
//                        ReadAt = _random.Next(0, 100) < 70 ? DateTime.UtcNow.AddDays(-_random.Next(1, 30)) : null,
//                        CreatedAt = DateTime.UtcNow.AddDays(-_random.Next(1, 60))
//                    });
//                }
//            }

//            await context.Notifications.AddRangeAsync(notifications);
//            await context.SaveChangesAsync();

//            Log.Information("✅ Created {Count} notifications", notifications.Count);
//        }

//        #endregion

//        #region OTP Seeding

//        private static async Task SeedOtpsAsync(
//            HealthcareDbContext context,
//            List<User> patients,
//            List<User> doctors)
//        {
//            Log.Information("🔐 Seeding OTPs...");

//            var otps = new List<Otp>();
//            var otpTypes = new[] { OtpType.Registration, OtpType.PasswordReset, OtpType.Login };

//            var allUsers = patients.Concat(doctors).ToList();
//            foreach (var user in allUsers.Take(30))
//            {
//                otps.Add(new Otp
//                {
//                    UserId = user.Id,
//                    OtpCode = _random.Next(100000, 999999).ToString(),
//                    OtpType = otpTypes[_random.Next(otpTypes.Length)],
//                    ExpiresAt = DateTime.UtcNow.AddMinutes(-_random.Next(60, 1440)),
//                    IsUsed = true,
//                    CreatedAt = DateTime.UtcNow.AddDays(-_random.Next(30, 90))
//                });
//            }

//            foreach (var user in allUsers.Take(10))
//            {
//                otps.Add(new Otp
//                {
//                    UserId = user.Id,
//                    OtpCode = _random.Next(100000, 999999).ToString(),
//                    OtpType = OtpType.Login,
//                    ExpiresAt = DateTime.UtcNow.AddMinutes(15),
//                    IsUsed = false,
//                    CreatedAt = DateTime.UtcNow.AddMinutes(-5)
//                });
//            }

//            await context.Otps.AddRangeAsync(otps);
//            await context.SaveChangesAsync();

//            Log.Information("✅ Created {Count} OTP records", otps.Count);
//        }

//        #endregion

//        #region Deposit (Dispute) Seeding

//        private static async Task SeedDepositsAsync(
//            HealthcareDbContext context,
//            List<Booking> bookings,
//            List<User> patients)
//        {
//            Log.Information("⚖️ Seeding deposits (disputes)...");

//            var deposits = new List<Deposit>();
//            var disputeReasons = new[]
//            {
//                "Doctor did not show up for the appointment",
//                "Appointment was cancelled without notice",
//                "Service quality was not as expected",
//                "Billing discrepancy",
//                "Want to reschedule the appointment",
//                "Medical records were not provided"
//            };

//            var resolutions = new[]
//            {
//                "Refund issued to patient",
//                "Appointment rescheduled at no extra cost",
//                "Partial refund provided",
//                "Issue resolved through communication",
//                "Complaint withdrawn by patient"
//            };

//            var eligibleBookings = bookings
//                .Where(b => b.Status == BookingStatus.Completed || b.Status == BookingStatus.Cancelled)
//                .OrderBy(x => Guid.NewGuid())
//                .Take(15);

//            foreach (var booking in eligibleBookings)
//            {
//                var isResolved = _random.Next(0, 100) < 70;

//                var patient = await context.Patients
//                    .Include(p => p.User)
//                    .FirstOrDefaultAsync(p => p.Id == booking.PatientId);

//                if (patient == null) continue;

//                var deposit = new Deposit
//                {
//                    BookingId = booking.Id,
//                    RaisedByUserId = patient.UserId,
//                    Reason = disputeReasons[_random.Next(disputeReasons.Length)],
//                    Status = isResolved ? DisputeStatus.Resolved : DisputeStatus.Open,
//                    Resolution = isResolved
//                        ? resolutions[_random.Next(resolutions.Length)]
//                        : "Dispute under review - awaiting admin investigation",
//                    ResolvedAt = isResolved ? DateTime.UtcNow.AddDays(-_random.Next(1, 15)) : null,
//                    CreatedAt = booking.CreatedAt.AddDays(_random.Next(1, 5)),
//                    UpdatedAt = DateTime.UtcNow.AddDays(-_random.Next(0, 3))
//                };

//                deposits.Add(deposit);
//            }

//            await context.Diposits.AddRangeAsync(deposits);
//            await context.SaveChangesAsync();

//            Log.Information("✅ Created {Count} deposit records", deposits.Count);
//        }

//        #endregion

//        #region FAQ Seeding

//        private static async Task SeedFaqsAsync(HealthcareDbContext context)
//        {
//            Log.Information("❓ Seeding FAQs...");

//            var faqs = new List<Faq>
//            {
//                new() { Question = "How do I book an appointment?",
//                       Answer = "You can book an appointment by browsing doctors, selecting a time slot, and confirming your booking.",
//                       Order = 1, IsActive = true, CreatedAt = DateTime.UtcNow.AddMonths(-6), UpdatedAt = DateTime.UtcNow.AddDays(-30) },

//                new() { Question = "Can I cancel my appointment?",
//                       Answer = "Yes, you can cancel appointments up to 24 hours before the scheduled time for a full refund.",
//                       Order = 2, IsActive = true, CreatedAt = DateTime.UtcNow.AddMonths(-6), UpdatedAt = DateTime.UtcNow.AddDays(-30) },

//                new() { Question = "What payment methods are accepted?",
//                       Answer = "We accept cash, credit/debit cards, and PayPal payments.",
//                       Order = 3, IsActive = true, CreatedAt = DateTime.UtcNow.AddMonths(-6), UpdatedAt = DateTime.UtcNow.AddDays(-30) },

//                new() { Question = "How do I reschedule an appointment?",
//                       Answer = "Go to your bookings, select the appointment, and choose a new time slot.",
//                       Order = 4, IsActive = true, CreatedAt = DateTime.UtcNow.AddMonths(-6), UpdatedAt = DateTime.UtcNow.AddDays(-30) },

//                new() { Question = "What if the doctor doesn't show up?",
//                       Answer = "If a doctor doesn't show up, you can file a dispute and receive a full refund.",
//                       Order = 5, IsActive = true, CreatedAt = DateTime.UtcNow.AddMonths(-6), UpdatedAt = DateTime.UtcNow.AddDays(-30) }
//            };

//            await context.Faqs.AddRangeAsync(faqs);
//            await context.SaveChangesAsync();

//            Log.Information("✅ Created {Count} FAQ entries", faqs.Count);
//        }

//        #endregion

//        #region Privacy Policy Seeding

//        private static async Task SeedPrivacyPoliciesAsync(HealthcareDbContext context)
//        {
//            Log.Information("📜 Seeding privacy policies...");

//            var policies = new List<PrivacyPolicy>
//            {
//                new()
//                {
//                    Content = @"# Privacy Policy
//## 1. Information We Collect
//We collect personal information including name, email, phone number, medical history, and location data.
//## 2. How We Use Your Information
//- To provide medical services
//- To process bookings and payments
//Last Updated: " + DateTime.UtcNow.ToString("MMMM dd, yyyy"),
//                    Version = "2.0",
//                    IsActive = true,
//                    EffectiveDate = DateTime.UtcNow.AddMonths(-3),
//                    CreatedAt = DateTime.UtcNow.AddMonths(-3),
//                    UpdatedAt = DateTime.UtcNow.AddMonths(-1)
//                }
//            };

//            await context.PrivacyPolicies.AddRangeAsync(policies);
//            await context.SaveChangesAsync();

//            Log.Information("✅ Created {Count} privacy policy versions", policies.Count);
//        }

//        #endregion
//    }
//}



using DoctorAppointment.Domain.Enum;
using DoctorAppointment.Domain.Models;
using DoctorAppointment.Infrastructure.Data;
using Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace DoctorAppointment.Infrastructure.Seeders
{
    /// <summary>
    /// Runtime database seeder for the Healthcare Appointment System
    /// </summary>
    public static class DatabaseSeeder
    {
        #region Static Data IDs

        // Role IDs
        private static readonly string AdminRoleId = "role-admin-001";
        private static readonly string DoctorRoleId = "role-doctor-001";
        private static readonly string PatientRoleId = "role-patient-001";

        // User IDs
        private static readonly string AdminUserId = "user-admin-001";
        private static readonly string Doctor1UserId = "user-doctor-001";
        private static readonly string Doctor2UserId = "user-doctor-002";
        private static readonly string Doctor3UserId = "user-doctor-003";
        private static readonly string Patient1UserId = "user-patient-001";
        private static readonly string Patient2UserId = "user-patient-002";
        private static readonly string Patient3UserId = "user-patient-003";

        // Patient Record IDs
        private static readonly string Patient1Id = "patient-001";
        private static readonly string Patient2Id = "patient-002";
        private static readonly string Patient3Id = "patient-003";

        #endregion

        /// <summary>
        /// Seeds all required data into the database
        /// </summary>
        public static async Task SeedAllDataAsync(IServiceProvider services)
        {
            try
            {
                var context = services.GetRequiredService<HealthcareDbContext>();
                var userManager = services.GetRequiredService<UserManager<User>>();
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole<string>>>();

                // Ensure database is created
                await context.Database.MigrateAsync();

                Log.Information("🔍 Checking if database needs seeding...");

                // Check if already seeded
                if (await context.Users.AnyAsync())
                {
                    Log.Information("✅ Database already contains data, skipping seed");
                    return;
                }

                Log.Information("🌱 Starting database seeding process...");

                // Seed in order of dependencies
                await SeedRolesAsync(roleManager);
                await SeedUsersAsync(userManager);
                await SeedDoctorsAsync(context);
                await SeedPatientsAsync(context);
                await SeedFaqsAsync(context);
                await SeedPrivacyPolicyAsync(context);
                await SeedDoctorAvailabilitiesAsync(context);

                await context.SaveChangesAsync();

                Log.Information("✅ Database seeding completed successfully");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "❌ Error occurred during database seeding");
                throw;
            }
        }

        #region Seed Methods

        private static async Task SeedRolesAsync(RoleManager<IdentityRole<string>> roleManager)
        {
            Log.Information("🌱 Seeding roles...");

            var roles = new[]
            {
                new IdentityRole<string>
                {
                    Id = AdminRoleId,
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                },
                new IdentityRole<string>
                {
                    Id = DoctorRoleId,
                    Name = "Doctor",
                    NormalizedName = "DOCTOR"
                },
                new IdentityRole<string>
                {
                    Id = PatientRoleId,
                    Name = "Patient",
                    NormalizedName = "PATIENT"
                }
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role.Name))
                {
                    var result = await roleManager.CreateAsync(role);
                    if (result.Succeeded)
                    {
                        Log.Information($"  ✅ Created role: {role.Name}");
                    }
                    else
                    {
                        Log.Error($"  ❌ Failed to create role {role.Name}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                    }
                }
            }
        }

        private static async Task SeedUsersAsync(UserManager<User> userManager)
        {
            Log.Information("🌱 Seeding users...");

            // Admin User
            await CreateUserIfNotExistsAsync(userManager, new User
            {
                Id = AdminUserId,
                UserName = "admin@healthcare.com",
                Email = "admin@healthcare.com",
                EmailConfirmed = true,
                MobileNumber = "+201000000000",
                Name = "System Administrator",
                UserType = UserType.Admin,
                IsActive = true,
                NotificationsEnabled = true,
                PhoneNumber = "+201000000000",
                PhoneNumberConfirmed = true,
                TwoFactorEnabled = false,
                LockoutEnabled = false
            }, "Admin@123", "Admin");

            // Doctor 1 - Cardiologist
            await CreateUserIfNotExistsAsync(userManager, new User
            {
                Id = Doctor1UserId,
                UserName = "dr.ahmed@healthcare.com",
                Email = "dr.ahmed@healthcare.com",
                EmailConfirmed = true,
                MobileNumber = "+201111111111",
                Name = "Dr. Ahmed Hassan",
                UserType = UserType.Doctor,
                IsActive = true,
                NotificationsEnabled = true,
                Birthdate = new DateTime(1980, 5, 15),
                Latitude = 30.0444,
                Longitude = 31.2357,
                PhoneNumber = "+201111111111",
                PhoneNumberConfirmed = true,
                TwoFactorEnabled = false,
                LockoutEnabled = false
            }, "Doctor@123", "Doctor");

            // Doctor 2 - Pediatrician
            await CreateUserIfNotExistsAsync(userManager, new User
            {
                Id = Doctor2UserId,
                UserName = "dr.fatima@healthcare.com",
                Email = "dr.fatima@healthcare.com",
                EmailConfirmed = true,
                MobileNumber = "+201222222222",
                Name = "Dr. Fatima Ali",
                UserType = UserType.Doctor,
                IsActive = true,
                NotificationsEnabled = true,
                Birthdate = new DateTime(1985, 8, 20),
                Latitude = 30.0626,
                Longitude = 31.2497,
                PhoneNumber = "+201222222222",
                PhoneNumberConfirmed = true,
                TwoFactorEnabled = false,
                LockoutEnabled = false
            }, "Doctor@123", "Doctor");

            // Doctor 3 - General Practitioner
            await CreateUserIfNotExistsAsync(userManager, new User
            {
                Id = Doctor3UserId,
                UserName = "dr.mohamed@healthcare.com",
                Email = "dr.mohamed@healthcare.com",
                EmailConfirmed = true,
                MobileNumber = "+201333333333",
                Name = "Dr. Mohamed Ibrahim",
                UserType = UserType.Doctor,
                IsActive = true,
                NotificationsEnabled = true,
                Birthdate = new DateTime(1978, 3, 10),
                Latitude = 30.0131,
                Longitude = 31.2089,
                PhoneNumber = "+201333333333",
                PhoneNumberConfirmed = true,
                TwoFactorEnabled = false,
                LockoutEnabled = false
            }, "Doctor@123", "Doctor");

            // Patient 1
            await CreateUserIfNotExistsAsync(userManager, new User
            {
                Id = Patient1UserId,
                UserName = "sarah.ahmed@email.com",
                Email = "sarah.ahmed@email.com",
                EmailConfirmed = true,
                MobileNumber = "+201555555555",
                Name = "Sarah Ahmed",
                UserType = UserType.Patient,
                IsActive = true,
                NotificationsEnabled = true,
                Birthdate = new DateTime(1995, 7, 25),
                Latitude = 30.0444,
                Longitude = 31.2357,
                PhoneNumber = "+201555555555",
                PhoneNumberConfirmed = true,
                TwoFactorEnabled = false,
                LockoutEnabled = false
            }, "Patient@123", "Patient");

            // Patient 2
            await CreateUserIfNotExistsAsync(userManager, new User
            {
                Id = Patient2UserId,
                UserName = "omar.khaled@email.com",
                Email = "omar.khaled@email.com",
                EmailConfirmed = true,
                MobileNumber = "+201666666666",
                Name = "Omar Khaled",
                UserType = UserType.Patient,
                IsActive = true,
                NotificationsEnabled = true,
                Birthdate = new DateTime(1990, 11, 30),
                Latitude = 30.0626,
                Longitude = 31.2497,
                PhoneNumber = "+201666666666",
                PhoneNumberConfirmed = true,
                TwoFactorEnabled = false,
                LockoutEnabled = false
            }, "Patient@123", "Patient");

            // Patient 3
            await CreateUserIfNotExistsAsync(userManager, new User
            {
                Id = Patient3UserId,
                UserName = "layla.hassan@email.com",
                Email = "layla.hassan@email.com",
                EmailConfirmed = true,
                MobileNumber = "+201777777777",
                Name = "Layla Hassan",
                UserType = UserType.Patient,
                IsActive = true,
                NotificationsEnabled = true,
                Birthdate = new DateTime(1988, 4, 18),
                Latitude = 30.0131,
                Longitude = 31.2089,
                PhoneNumber = "+201777777777",
                PhoneNumberConfirmed = true,
                TwoFactorEnabled = false,
                LockoutEnabled = false
            }, "Patient@123", "Patient");
        }

        private static async Task CreateUserIfNotExistsAsync(
            UserManager<User> userManager,
            User user,
            string password,
            string role)
        {
            var existingUser = await userManager.FindByEmailAsync(user.Email);
            if (existingUser == null)
            {
                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                    Log.Information($"  ✅ Created user: {user.Email} ({role})");
                }
                else
                {
                    Log.Error($"  ❌ Failed to create user {user.Email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
            else
            {
                Log.Information($"  ⏭️  User already exists: {user.Email}");
            }
        }

        private static async Task SeedDoctorsAsync(HealthcareDbContext context)
        {
            Log.Information("🌱 Seeding doctors...");

            if (await context.Doctors.AnyAsync())
            {
                Log.Information("  ⏭️  Doctors already seeded");
                return;
            }

            var now = DateTime.UtcNow;

            var doctors = new[]
            {
                new Doctor
                {
                    UserId = Doctor1UserId,
                    Specialty = "Cardiology",
                    LicenseNumber = "CARD-2020-001",
                    Bio = "Experienced cardiologist with 15+ years of practice. Specialized in interventional cardiology and heart disease prevention.",
                    ClinicAddress = "123 Medical Center, Cairo, Egypt",
                    ClinicLatitude = 30.0444,
                    ClinicLongitude = 31.2357,
                    SessionPrice = 500.00m,
                    Status = DoctorStatus.Approved,
                    ApprovedAt = now.AddDays(-30),
                    UpdatedAt = now
                },
                new Doctor
                {
                    UserId = Doctor2UserId,
                    Specialty = "Pediatrics",
                    LicenseNumber = "PED-2019-015",
                    Bio = "Dedicated pediatrician focused on child health and development. Experienced in treating children from newborns to teenagers.",
                    ClinicAddress = "456 Children's Hospital, Giza, Egypt",
                    ClinicLatitude = 30.0626,
                    ClinicLongitude = 31.2497,
                    SessionPrice = 400.00m,
                    Status = DoctorStatus.Approved,
                    ApprovedAt = now.AddDays(-45),
                    UpdatedAt = now
                },
                new Doctor
                {
                    UserId = Doctor3UserId,
                    Specialty = "General Practice",
                    LicenseNumber = "GP-2018-088",
                    Bio = "General practitioner with broad medical knowledge. Providing comprehensive healthcare services for all ages.",
                    ClinicAddress = "789 Family Clinic, Alexandria, Egypt",
                    ClinicLatitude = 30.0131,
                    ClinicLongitude = 31.2089,
                    SessionPrice = 300.00m,
                    Status = DoctorStatus.Approved,
                    ApprovedAt = now.AddDays(-60),
                    UpdatedAt = now
                }
            };

            await context.Doctors.AddRangeAsync(doctors);
            Log.Information($"  ✅ Seeded {doctors.Length} doctors");
        }

        private static async Task SeedPatientsAsync(HealthcareDbContext context)
        {
            Log.Information("🌱 Seeding patients...");

            if (await context.Patients.AnyAsync())
            {
                Log.Information("  ⏭️  Patients already seeded");
                return;
            }

            var now = DateTime.UtcNow;

            var patients = new[]
            {
                new Patient
                {
                    UserId = Patient1UserId,
                    UpdatedAt = now
                },
                new Patient
                {
                    UserId = Patient2UserId,
                    UpdatedAt = now
                },
                new Patient
                {
                    UserId = Patient3UserId,
                    UpdatedAt = now
                }
            };

            await context.Patients.AddRangeAsync(patients);
            Log.Information($"  ✅ Seeded {patients.Length} patients");
        }

        private static async Task SeedFaqsAsync(HealthcareDbContext context)
        {
            Log.Information("🌱 Seeding FAQs...");

            if (await context.Faqs.AnyAsync())
            {
                Log.Information("  ⏭️  FAQs already seeded");
                return;
            }

            var now = DateTime.UtcNow;

            var faqs = new[]
            {
                new Faq
                {
                    Id = "faq-001",
                    Question = "How do I book an appointment?",
                    Answer = "To book an appointment, simply search for a doctor by specialty or name, select an available time slot, and confirm your booking. You'll receive a confirmation notification.",
                    Order = 1,
                    IsActive = true,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Faq
                {
                    Id = "faq-002",
                    Question = "Can I cancel or reschedule my appointment?",
                    Answer = "Yes, you can cancel or reschedule your appointment up to 24 hours before the scheduled time through your bookings page. Please note that cancellation policies may vary by doctor.",
                    Order = 2,
                    IsActive = true,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Faq
                {
                    Id = "faq-003",
                    Question = "What payment methods are accepted?",
                    Answer = "We accept various payment methods including credit/debit cards, mobile wallets, and cash payments. You can choose your preferred payment method during the booking process.",
                    Order = 3,
                    IsActive = true,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Faq
                {
                    Id = "faq-004",
                    Question = "How do I contact my doctor?",
                    Answer = "After booking an appointment, you can communicate with your doctor through our secure messaging system. Simply go to your bookings and select the chat option.",
                    Order = 4,
                    IsActive = true,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Faq
                {
                    Id = "faq-005",
                    Question = "Is my medical information secure?",
                    Answer = "Yes, we take data security very seriously. All your medical information is encrypted and stored securely. We comply with international healthcare data protection standards.",
                    Order = 5,
                    IsActive = true,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Faq
                {
                    Id = "faq-006",
                    Question = "What should I bring to my appointment?",
                    Answer = "Please bring a valid ID, your insurance card (if applicable), a list of current medications, and any relevant medical records or test results.",
                    Order = 6,
                    IsActive = true,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Faq
                {
                    Id = "faq-007",
                    Question = "How do I update my medical history?",
                    Answer = "You can update your medical history in your profile settings under the 'Medical Information' section. This information is securely stored and only shared with your healthcare providers.",
                    Order = 7,
                    IsActive = true,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Faq
                {
                    Id = "faq-008",
                    Question = "Can family members book appointments through my account?",
                    Answer = "Yes, you can add family members to your account and book appointments on their behalf. Each family member will have their own medical profile.",
                    Order = 8,
                    IsActive = true,
                    CreatedAt = now,
                    UpdatedAt = now
                }
            };

            await context.Faqs.AddRangeAsync(faqs);
            Log.Information($"  ✅ Seeded {faqs.Length} FAQs");
        }

        private static async Task SeedPrivacyPolicyAsync(HealthcareDbContext context)
        {
            Log.Information("🌱 Seeding privacy policy...");

            if (await context.PrivacyPolicies.AnyAsync())
            {
                Log.Information("  ⏭️  Privacy policy already seeded");
                return;
            }

            var now = DateTime.UtcNow;

            var privacyPolicy = new PrivacyPolicy
            {
                Id = "privacy-policy-001",
                Content = @"# Privacy Policy

## 1. Information We Collect

We collect personal information that you provide to us, including:
- Personal identification information (name, email address, phone number, date of birth)
- Medical information (medical history, symptoms, prescriptions)
- Appointment details and preferences
- Payment information
- Location data (with your permission)

## 2. How We Use Your Information

We use the collected information for:
- Facilitating appointment bookings with healthcare providers
- Processing payments and maintaining financial records
- Communicating appointment details, reminders, and updates
- Improving our services and user experience
- Sending important notifications about your healthcare
- Complying with legal and regulatory requirements

## 3. Data Security

We implement industry-standard security measures to protect your personal information:
- All data is encrypted both in transit and at rest using SSL/TLS protocols
- Access to personal information is restricted to authorized personnel only
- Regular security audits and vulnerability assessments
- Secure data centers with physical and digital safeguards
- Regular backups to prevent data loss

## 4. Information Sharing

We respect your privacy and do not sell or rent your personal information. We may share your information only in the following circumstances:
- With your chosen healthcare providers to facilitate appointments and treatment
- With payment processors to handle transactions
- With service providers who assist in operating our platform (under strict confidentiality agreements)
- When required by law or legal process
- To protect the rights, property, or safety of our users or others

## 5. Your Rights

You have the right to:
- Access your personal information and request a copy
- Correct inaccurate or incomplete data
- Request deletion of your data (subject to legal retention requirements)
- Opt-out of marketing communications
- Object to processing of your personal data
- Request data portability
- Withdraw consent at any time

To exercise these rights, please contact us at privacy@healthcare.com

## 6. Cookies and Tracking Technologies

We use cookies and similar technologies to:
- Maintain your session and remember your preferences
- Analyze site usage and improve functionality
- Provide personalized content and features

You can control cookie settings through your browser preferences.

## 7. Data Retention

We retain your personal information for as long as necessary to:
- Provide our services to you
- Comply with legal obligations
- Resolve disputes and enforce agreements

Medical records are retained according to applicable healthcare regulations.

## 8. Children's Privacy

Our services are not intended for children under 18. We do not knowingly collect personal information from children. If you believe we have collected information from a child, please contact us immediately.

## 9. International Data Transfers

If you are located outside Egypt, please note that your information may be transferred to and processed in Egypt. We ensure appropriate safeguards are in place for such transfers.

## 10. Changes to This Policy

We may update this privacy policy periodically to reflect changes in our practices or legal requirements. We will notify users of significant changes via:
- Email notification to registered users
- Prominent notice on our website
- In-app notifications

Continued use of our services after changes indicates acceptance of the updated policy.

## 11. Third-Party Services

Our platform may contain links to third-party websites or services. We are not responsible for the privacy practices of these external sites. We encourage you to review their privacy policies.

## 12. Contact Us

For privacy-related questions, concerns, or requests:
- Email: privacy@healthcare.com
- Phone: +20 100 000 0000
- Address: Healthcare Privacy Office, Cairo, Egypt

## 13. Data Protection Officer

For matters related to data protection and privacy compliance:
- Email: dpo@healthcare.com

## 14. Regulatory Compliance

We comply with applicable data protection regulations including:
- Egyptian Data Protection Laws
- International healthcare data standards
- GDPR principles (where applicable)

Last Updated: January 2025
Version: 1.0.0",
                Version = "1.0.0",
                IsActive = true,
                EffectiveDate = new DateTime(2025, 1, 1),
                CreatedAt = now,
                UpdatedAt = now
            };

            await context.PrivacyPolicies.AddAsync(privacyPolicy);
            Log.Information("  ✅ Seeded privacy policy");
        }

        private static async Task SeedDoctorAvailabilitiesAsync(HealthcareDbContext context)
        {
            Log.Information("🌱 Seeding doctor availabilities...");

            if (await context.DoctorAvailabilities.AnyAsync())
            {
                Log.Information("  ⏭️  Doctor availabilities already seeded");
                return;
            }

            var now = DateTime.UtcNow;
            var startDate = now.Date.AddDays(1); // Start from tomorrow
            var availabilities = new List<DoctorAvailability>();

            // Generate availabilities for the next 14 days
            for (int day = 0; day < 14; day++)
            {
                var currentDate = startDate.AddDays(day);

                // Skip Fridays (day 5 in DayOfWeek enum)
                if (currentDate.DayOfWeek == DayOfWeek.Friday)
                    continue;

                // Doctor 1 - Morning shift (9 AM - 1 PM)
                availabilities.Add(new DoctorAvailability
                {
                    Id = $"avail-dr1-{day:D2}-morning",
                    DoctorId = Doctor1UserId,
                    AvailableDate = currentDate,
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(13, 0, 0),
                    IsAvailable = true,
                    CreatedAt = now,
                    UpdatedAt = now
                });

                // Doctor 1 - Evening shift (5 PM - 9 PM)
                availabilities.Add(new DoctorAvailability
                {
                    Id = $"avail-dr1-{day:D2}-evening",
                    DoctorId = Doctor1UserId,
                    AvailableDate = currentDate,
                    StartTime = new TimeSpan(17, 0, 0),
                    EndTime = new TimeSpan(21, 0, 0),
                    IsAvailable = true,
                    CreatedAt = now,
                    UpdatedAt = now
                });

                // Doctor 2 - Morning shift (8 AM - 2 PM)
                availabilities.Add(new DoctorAvailability
                {
                    Id = $"avail-dr2-{day:D2}-morning",
                    DoctorId = Doctor2UserId,
                    AvailableDate = currentDate,
                    StartTime = new TimeSpan(8, 0, 0),
                    EndTime = new TimeSpan(14, 0, 0),
                    IsAvailable = true,
                    CreatedAt = now,
                    UpdatedAt = now
                });

                // Doctor 3 - Full day (10 AM - 8 PM)
                availabilities.Add(new DoctorAvailability
                {
                    Id = $"avail-dr3-{day:D2}-fullday",
                    DoctorId = Doctor3UserId,
                    AvailableDate = currentDate,
                    StartTime = new TimeSpan(10, 0, 0),
                    EndTime = new TimeSpan(20, 0, 0),
                    IsAvailable = true,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            }

            await context.DoctorAvailabilities.AddRangeAsync(availabilities);
            Log.Information($"  ✅ Seeded {availabilities.Count} doctor availability slots");
        }

        #endregion
    }
}