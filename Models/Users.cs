using System;
using System.Linq;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;

namespace SoftwareProjectManagementApp.Models;

public static class Users
{
	public static User? CurrentUser;


	public static bool IsUserAuthorized()
	{
		return CurrentUser != null;
	}

	// Signs out of the current session
	public static void SignOut()
	{
		CurrentUser = null;
	}

	// Check if a username and password are valid
	public static bool AuthenticateUser(string username, string password)
	{
		using var db = new AppDbContext();

		// Find matching user in the database
		var user = db.Users.ToList().FirstOrDefault(u => u.Username == username);
		if (user is null) 
			return false;

		// Check if password is correct
		var valid = VerifyPassword(password, user.PasswordSalt, user.PasswordHash);
		if (!valid)
			return false;

		// Set the current user
		CurrentUser = user;
		return true;
	}

	// Password encryption/decryption functions

	// Hash a password for safe storing
	static (byte[] Salt, byte[] Hash) HashPassword(string password)
	{
		byte[] salt = RandomNumberGenerator.GetBytes(16);
		byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
			password,
			salt,
			iterations: 600_000,
			hashAlgorithm: HashAlgorithmName.SHA256,
			outputLength: 32);

		return (salt, hash);
	}

	// Verify if a password matches a hashed password
	static bool VerifyPassword(string password, byte[] salt, byte[] storedHash)
	{
		byte[] candidate = Rfc2898DeriveBytes.Pbkdf2(
			password,
			salt,
			iterations: 600_000,
			hashAlgorithm: HashAlgorithmName.SHA256,
			outputLength: storedHash.Length);

		return CryptographicOperations.FixedTimeEquals(candidate, storedHash);
	}

	// Creates a new user account. Returns false if there is already a user with that username
	public static bool CreateUser(string username, string password)
	{
		using var db = new AppDbContext();
		if (db.Users.ToList().FirstOrDefault(u => u.Username == username) is not null)
			return false;

		var (salt, hash) = HashPassword(password);
		var newUser = new User() { PasswordHash = hash, PasswordSalt = salt, Username = username};

		db.Users.Add(newUser);
		db.SaveChanges();
		return true;
	}
}

// Class representing an individual user
public class User
{
	public int Id { get; set; }
	public required string Username { get; set; }
	public required byte[] PasswordHash { get; set; }
	public required byte[] PasswordSalt { get; set; }
}