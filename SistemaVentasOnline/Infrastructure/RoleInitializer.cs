using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using SistemaVentasOnline.Models;

namespace SistemaVentasOnline.Infrastructure
{
    public class RoleInitializer
    {
        public static void Initialize()
        {
            using (var context = new ApplicationDbContext())
            {
                var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));
                var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(context));

                // Crear roles si no existen
                string[] roleNames = { "Administrador", "Vendedor", "Cliente" };

                foreach (var roleName in roleNames)
                {
                    if (!roleManager.RoleExists(roleName))
                    {
                        roleManager.Create(new IdentityRole(roleName));
                    }
                }

                // Crear usuario Administrador por defecto
                var adminEmail = "admin@sistema.com";
                var adminUser = userManager.FindByEmail(adminEmail);

                if (adminUser == null)
                {
                    var newAdmin = new ApplicationUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        EmailConfirmed = true
                    };

                    var result = userManager.Create(newAdmin, "Admin123!");

                    if (result.Succeeded)
                    {
                        userManager.AddToRole(newAdmin.Id, "Administrador");
                    }
                }

                // Crear usuario Vendedor por defecto
                var vendedorEmail = "vendedor@sistema.com";
                var vendedorUser = userManager.FindByEmail(vendedorEmail);

                if (vendedorUser == null)
                {
                    var newVendedor = new ApplicationUser
                    {
                        UserName = vendedorEmail,
                        Email = vendedorEmail,
                        EmailConfirmed = true
                    };

                    var result = userManager.Create(newVendedor, "Vendedor123!");

                    if (result.Succeeded)
                    {
                        userManager.AddToRole(newVendedor.Id, "Vendedor");
                    }
                }

                // Crear usuario Cliente por defecto
                var clienteEmail = "cliente@sistema.com";
                var clienteUser = userManager.FindByEmail(clienteEmail);

                if (clienteUser == null)
                {
                    var newCliente = new ApplicationUser
                    {
                        UserName = clienteEmail,
                        Email = clienteEmail,
                        EmailConfirmed = true
                    };

                    var result = userManager.Create(newCliente, "Cliente123!");

                    if (result.Succeeded)
                    {
                        userManager.AddToRole(newCliente.Id, "Cliente");
                    }
                }

                context.SaveChanges();
            }
        }
    }
}