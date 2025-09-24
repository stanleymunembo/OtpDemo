namespace OtpDemo.Models;

/// <summary>
/// Represents the request body for requesting a one-time password (OTP).
/// </summary>
public class OtpRequest
{
    /// <summary>
    /// Gets or sets the user's email address.
    /// </summary>
    public string Email { get; set; }
}
