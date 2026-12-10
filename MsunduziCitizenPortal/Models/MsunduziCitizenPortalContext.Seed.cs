using Microsoft.EntityFrameworkCore;

namespace MsunduziCitizenPortal.Models;

// Kept in its own file so it survives re-running Scaffold-DbContext.
public partial class MsunduziCitizenPortalContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        // Roles the app needs: registration looks up "Citizen" by name.
        modelBuilder.Entity<Role>().HasData(
            new Role { RoleId = 1, RoleName = "Citizen" },
            new Role { RoleId = 2, RoleName = "Admin" },
            new Role { RoleId = 3, RoleName = "Employer" });
    }
}
