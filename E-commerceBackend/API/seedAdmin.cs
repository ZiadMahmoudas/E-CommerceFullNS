using System.Security.Cryptography;
using API.Database;
using API.Entities;

public class seedAdmin
{
    private static string HashPasswordWithPepper(string password, string pepper)
    {
        var pepperedPassword = password + pepper;

        byte[] saltBytes = new byte[16];
        RandomNumberGenerator.Fill(saltBytes);

        using var pbkdf2 = new Rfc2898DeriveBytes(pepperedPassword, saltBytes, 100_000, HashAlgorithmName.SHA256);
        byte[] hashBytes = pbkdf2.GetBytes(32);

        byte[] result = new byte[48];
        Buffer.BlockCopy(saltBytes, 0, result, 0, 16);
        Buffer.BlockCopy(hashBytes, 0, result, 16, 32);

        return Convert.ToBase64String(result);
    }

    public static void Seed(IApplicationBuilder app)
    {
        var scope = app.ApplicationServices.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DataContext>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        if (!context.Person.Any(p => p.Role == "Admin"))
        {
            var pepper = config["Security:Pepper"]!;

            var admin = new Persons
            {
                UserName = "admin",
                Email = "admin@gmail.com",
                Role = "Admin",
                PasswordHash = HashPasswordWithPepper("12345", pepper),
                PasswordSalt = string.Empty,
            };

            context.Person.Add(admin);
            context.SaveChanges();
        }
    }
}