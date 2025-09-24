using OtpDemo.Interface;
using OtpDemo.Services;
using System.Text.RegularExpressions;

namespace OtpDemo.Services;

/// <summary>
/// Implements the logic for OTP generation, storage, and validation.
/// </summary>
public class OtpService : IOtpService
{
    // In a real application, you would use a more secure, persistent store.
    private readonly Dictionary<string, string> _otpStore = new Dictionary<string, string>();
    private readonly Random _random = new Random();

    /// <inheritdoc/>
    public bool RequestOtp(string email)
    {
        if (!IsValidEmail(email))
        {
            return false;
        }

        var otp = GenerateOtp();
        _otpStore[email] = otp;
        SimulateEmailSend(email, otp);

        return true;
    }

    /// <inheritdoc/>
    public bool VerifyOtp(string email, string otp)
    {
        if (_otpStore.TryGetValue(email, out var storedOtp) && storedOtp == otp)
        {
            _otpStore.Remove(email); // Remove the OTP after successful verification
            return true;
        }
        return false;
    }

    /// <summary>
    /// Validates an email address using a simple regex.
    /// </summary>
    private bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }
        string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}$";
        return Regex.IsMatch(email, pattern);
    }

    /// <summary>
    /// Generates a random 6-digit OTP.
    /// </summary>
    private string GenerateOtp()
    {
        return _random.Next(100000, 999999).ToString();
    }

    /// <summary>
    /// Simulates sending an email with the OTP to the recipient.
    /// </summary>
    private void SimulateEmailSend(string recipientEmail, string otp)
    {
        Console.WriteLine($"\n[DEMO] Simulating email delivery to {recipientEmail}...");
        Console.WriteLine($"[DEMO] Your verification code is: {otp}");
    }
}