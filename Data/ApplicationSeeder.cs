using CAPA.Models;
using Microsoft.AspNetCore.Identity;

namespace CAPA.Data
{
    public class ApplicationSeeder
    {
        // ApplicationSeeder.cs (Executed via IHost.Run())

        public async static Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            var roles = new List<string> {
        "Admin", "QA Manager", "Department Lead",
        "Investigator", "Initiator", "Viewer"
    };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        public static void SeedDepartments(AppDbContext context)
        {
            if (!context.Departments.Any())
            {
                context.Departments.AddRange(
                    new Department { Name = "Fabrication" },
                    new Department { Name = "Assembly" },
                    new Department { Name = "Quality Assurance" },
                    new Department { Name = "Warehouse" }
                );
                context.SaveChanges();
            }
        }

        // ApplicationSeeder.cs (Continued)

        public async static Task SeedUsersAsync(UserManager<ApplicationUser> userManager, AppDbContext context)
        {
            // 1. Get seeded Department IDs
            var qaDeptId = context.Departments.First(d => d.Name == "Quality Assurance").Id;
            var fabDeptId = context.Departments.First(d => d.Name == "Fabrication").Id;

            // 2. Create QA Manager User
            var qaManagerUser = new ApplicationUser
            {
                UserName = "qamanager@capa.com",
                Email = "qamanager@capa.com",
                FullName = "Sarah QA Manager",
                DepartmentId = qaDeptId
            };

            if (await userManager.FindByEmailAsync(qaManagerUser.Email) == null)
            {
                await userManager.CreateAsync(qaManagerUser, "QaManager@123");
                await userManager.AddToRoleAsync(qaManagerUser, "QA Manager");
                await userManager.AddToRoleAsync(qaManagerUser, "Investigator");

                // Make this user the Department Lead for QA (updates the Department table)
                var qaDept = await context.Departments.FindAsync(qaDeptId);
                qaDept.LeadUserId = qaManagerUser.Id;
                context.Departments.Update(qaDept);
            }

            // 3. Create Initiator User (Fabrication)
            var initiatorUser = new ApplicationUser { /* ... */ };
            // ... add more users and assign roles/departments

            await context.SaveChangesAsync();
        }

        // ApplicationSeeder.cs (Continued)

        public static void SeedWorkflowSteps(AppDbContext context)
        {
            if (!context.WorkflowSteps.Any())
            {
                context.WorkflowSteps.AddRange(
                    // Transition 1: New -> Investigation (Auto by Initiator)
                    new WorkflowStep
                    {
                        FromStatus = (CAPA.Models.NonConformityStatus)NonConformityStatus.New,
                        ToStatus = (CAPA.Models.NonConformityStatus)NonConformityStatus.Investigation,
                        RequiresApproval = false
                    },
                    // Transition 2: Investigation -> ActionPlanning (Requires QAM Approval & RCA)
                    new WorkflowStep
                    {
                        FromStatus = (CAPA.Models.NonConformityStatus)NonConformityStatus.Investigation,
                        ToStatus = (CAPA.Models.NonConformityStatus)NonConformityStatus.ActionPlanning,
                        RequiresApproval = true,
                        RequiredRole = "QA Manager",
                        RequiredArtifact = ArtifactRequirement.RCAEntry
                    },
                     // Transition 3: Verification -> Closed (Requires QAM Approval & All Actions Verified)
                     new WorkflowStep
                     {
                         FromStatus = (CAPA.Models.NonConformityStatus)NonConformityStatus.Verification,
                         ToStatus = (CAPA.Models.NonConformityStatus)NonConformityStatus.Closed,
                         RequiresApproval = true,
                         RequiredRole = "QA Manager",
                         RequiredArtifact = ArtifactRequirement.AllActionsVerified,
                         IsAutomatedTransition = true
                     }
                );
                context.SaveChanges();
            }
        }
    }
}
