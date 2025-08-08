using MultiHospitalAppointmentSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace MultiHospitalAppointmentSystem.Data
{
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context)
        {
            // Apply any pending migrations
            context.Database.Migrate();

            // ✅ Seed Roles
            if (!context.Roles.Any())
            {
                context.Roles.AddRange(
                    new Role { RoleName = "Admin" },
                    new Role { RoleName = "Doctor" },
                    new Role { RoleName = "Patient" }
                );
                context.SaveChanges();
            }

            // ✅ Seed Hospital
            if (!context.Hospitals.Any())
            {
                context.Hospitals.Add(new Hospital
                {
                    HospitalName = "Apollo Hospital",
                    Address = "123 Main Street",
                    ContactNumber = "9876543210",
                    Email = "info@apollo.com"
                });
                context.SaveChanges();
            }

            // ✅ Get the HospitalID and RoleID
            var hospitalId = context.Hospitals.First().HospitalID;
            var adminRoleId = context.Roles.First(r => r.RoleName == "Admin").RoleID;

            // ✅ Seed Admin User
            if (!context.Users.Any(u => u.Username == "admin"))
            {
                var admin = new User
                {
                    Username = "admin",
                    Password = "admin123", // In real applications, use hashed passwords
                    Email = "admin@hospital.com",
                    HospitalID = hospitalId,
                    RoleID = adminRoleId
                };

                context.Users.Add(admin);
                context.SaveChanges();
            }
        }
    }
}
