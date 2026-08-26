using ButtaLoveMVC.Data.Contacts;
using ButtaLoveMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ButtaLoveMVC.Utils
{
    public class DbInitializer(ILogger<DbInitializer> logger, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager, IOptions<Client> clientInfo, IOptions<Developer> devInfo)
    {
        public async Task SeedData()
        {
            try
            {
                //Create Roles
                if(!await roleManager.RoleExistsAsync("Admin"))
                {
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                }
                if(!await roleManager.RoleExistsAsync("Member"))
                {
                    await roleManager.CreateAsync(new IdentityRole("Member"));
                }

                //Create initial admin users
                IList<AppUser> adminUsers = await userManager.GetUsersInRoleAsync("Admin");
                if (!adminUsers.Any())
                {
                    //Annessia
                    if (await userManager.FindByEmailAsync(clientInfo.Value?.Email) == null)
                    {
                        AppUser annessia = new()
                        {
                            SecurityStamp = Guid.NewGuid().ToString(),
                            UserName = clientInfo.Value?.Email,
                            Email = clientInfo.Value?.Email,
                            EmailConfirmed = true,
                            BirthMonth = 1,
                            BirthDay = 14,
                            CreatedAt = DateTime.Now
                        };
                        var annessiaResult = await userManager.CreateAsync(annessia, "RudySchwartz32$");
                        if (annessiaResult.Succeeded)
                        {
                            await userManager.AddToRoleAsync(annessia, "Admin");
                            logger.LogInformation("Annessia's account created successfully.");
                        }
                    }
                    //Jake
                    if (await userManager.FindByEmailAsync(devInfo.Value.Email) == null)
                    {
                        AppUser jake = new()
                        {
                            SecurityStamp = Guid.NewGuid().ToString(),
                            UserName = devInfo.Value?.Email,
                            Email = devInfo.Value?.Email,
                            EmailConfirmed = true,
                            BirthMonth = 12,
                            BirthDay = 20,
                            CreatedAt = DateTime.Now
                        };
                        var jakeResult = await userManager.CreateAsync(jake, "RudySchwartz32$");
                        if (jakeResult.Succeeded)
                        {
                            await userManager.AddToRoleAsync(jake, "Admin");
                           logger.LogInformation("Jake's account created successfully.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred during the database seeding process for ButtaLoveMVC.");
            }
        }
    }
}
