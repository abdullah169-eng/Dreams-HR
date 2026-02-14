using Dreams.HR.DAL.Data.Contexts;
using Dreams.HR.DAL.Model;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.Json;

namespace Dreams.HR.DAL.Data
{
    public class AppDbSeed
    {
        public async static Task SeedAsync(AppDbContext _context)
        {
            var userRole = new IdentityUserRole<string>();
            
            // Role
            if (_context.Roles.Count() == 0)
            {
                var role = new IdentityRole() { Name = "Admin" };
                await _context.Roles.AddAsync(role);
                await _context.SaveChangesAsync();
                userRole.RoleId = role.Id;
            }
            // User
            if (_context.Users.Count() == 0)
            {
                var user = new ApplicationUser
                {
                    Email = "admin@gmail.com",
                    UserName = "Admin",
                    FirstName = "MyAdmin",
                    LastName = "",
                    IsAgree = true,
                    // Ensure lookups by normalized fields succeed
                    NormalizedEmail = "admin@gmail.com".ToUpperInvariant(),
                    NormalizedUserName = "Admin".ToUpperInvariant(),
                    SecurityStamp = Guid.NewGuid().ToString(),
                    EmailConfirmed = true,
                };
                var hasher = new PasswordHasher<ApplicationUser>();
                user.PasswordHash = hasher.HashPassword(user, "P@ssw0rd");
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();
                userRole.UserId = user.Id;
            }
            // User Role
            if (_context.UserRoles.Count() == 0)
            {
                await _context.UserRoles.AddAsync(userRole);
                await _context.SaveChangesAsync();
            }
        }
    }
}