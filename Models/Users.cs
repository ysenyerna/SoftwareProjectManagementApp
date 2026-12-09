using System;
using System.Security.Cryptography;

namespace SoftwareProjectManagementApp.Models;

public static class Users
{
	public static User? CurrentUser;


	public static bool IsUserAuthorized()
	{
		return true;
		//return CurrentUser != null;
	}

	// Check if a username and password are valid
	public static bool AuthenticateUser(string user, string pass)
	{
		// TODO: Implement proper password verification

		// Placeholder password verification
		User tempUser = new() { Username = "admin", Password = "password"};
		if (tempUser.Username != user || tempUser.Password != pass)
			return false;

		// Set the current user
		CurrentUser = tempUser;
		return true;
	}

}

// Class representing an individual user
public class User
{
	public required string Username;
	public required string Password;
}