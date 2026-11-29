using FinanTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanTech.Api.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context,
        IConfiguration configuration)
    {
        // Registrar tipos de préstamos
        if (!await context.TiposPrestamo.AnyAsync())
        {
            context.TiposPrestamo.AddRange(

                new TipoPrestamo
                {
                    Nombre = "Préstamo Personal",
                    Descripcion = "Financiamiento para gastos personales.",
                    TasaInteresAnual = 18,
                    MontoMinimo = 500,
                    MontoMaximo = 30000,
                    PlazoMaximoMeses = 36,
                    Estado = true
                },

                new TipoPrestamo
                {
                    Nombre = "Préstamo Vehicular",
                    Descripcion = "Financiamiento para adquirir vehículos.",
                    TasaInteresAnual = 12,
                    MontoMinimo = 5000,
                    MontoMaximo = 100000,
                    PlazoMaximoMeses = 60,
                    Estado = true
                },

                new TipoPrestamo
                {
                    Nombre = "Préstamo Empresarial",
                    Descripcion = "Financiamiento para negocios y empresas.",
                    TasaInteresAnual = 15,
                    MontoMinimo = 2000,
                    MontoMaximo = 150000,
                    PlazoMaximoMeses = 60,
                    Estado = true
                },

                new TipoPrestamo
                {
                    Nombre = "Préstamo Educativo",
                    Descripcion = "Financiamiento para estudios.",
                    TasaInteresAnual = 8,
                    MontoMinimo = 1000,
                    MontoMaximo = 25000,
                    PlazoMaximoMeses = 48,
                    Estado = true
                }
            );

            await context.SaveChangesAsync();
        }

        // Registrar administrador
        var correoAdmin = "admin@finantech.com";

        if (!await context.Usuarios.AnyAsync(
            u => u.Correo == correoAdmin))
        {
            var password = configuration["Admin:Password"];

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Configure la contraseña del administrador.");
            }

            var administrador = new Usuario
            {
                Nombres = "Administrador",
                Apellidos = "FinanTech",
                Dni = "00000000",
                Correo = correoAdmin,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Telefono = "900000000",
                Estado = true,
                RolId = 1,
                FechaRegistro = DateTime.UtcNow
            };

            context.Usuarios.Add(administrador);

            await context.SaveChangesAsync();
        }
    }
}