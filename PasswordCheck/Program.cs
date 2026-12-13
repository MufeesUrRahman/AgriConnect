using Microsoft.AspNetCore.Identity;

var email = "admin123@gmail.com";

Console.Write("Enter your Admin password: ");
var password = Console.ReadLine() ?? "";

Console.Write("Enter the stored password hash: ");
var hash = Console.ReadLine() ?? "";

var hasher = new PasswordHasher<string>();
var result = hasher.VerifyHashedPassword(email, hash, password);

Console.WriteLine(result == PasswordVerificationResult.Failed
    ? "PASSWORD DOES NOT MATCH"
    : "PASSWORD MATCHES");
