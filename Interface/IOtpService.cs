namespace OtpDemo.Interface;

/// <summary>
/// Defines the contract for a service that handles OTP generation and verification.
/// </summary>
public interface IOtpService
{
    /// <summary>
    /// Generates a new OTP for the given email and sends it.
    /// </summary>
    /// <param name="email">The email address to send the OTP to.</param>
    /// <returns>A boolean indicating if the OTP was successfully requested.</returns>
    bool RequestOtp(string email);

    /// <summary>
    /// Verifies if the provided OTP is valid for the given email.
    /// </summary>
    /// <param name="email">The email address associated with the OTP.</param>
    /// <param name="otp">The OTP provided by the user.</param>
    /// <returns>True if the OTP is valid, otherwise false.</returns>
    bool VerifyOtp(string email, string otp);
}
