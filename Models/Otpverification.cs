namespace OtpDemo.Models;

/// <summary>
/// Represents the request body for verifying a one-time password (OTP).
/// </summary>
public class OtpVerification
{
    /// <summary>
    /// Gets or sets the user's email address.
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Gets or sets the one-time password entered by the user.
    /// </summary>
    public string Otp { get; set; }
}
