using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OtpDemo.Interface;
using OtpDemo.Models;

namespace OtpDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IOtpService _otpService;

    public AuthController(IOtpService otpService)
    {
        _otpService = otpService;
    }

    /// <summary>
    /// Requests an OTP to be sent to the specified email address.
    /// </summary>
    [HttpPost("request-otp")]
    public IActionResult RequestOtp([FromBody] OtpRequest request)
    {
        if (_otpService.RequestOtp(request.Email))
        {
            return Ok(new { message = "OTP requested. Check your console for the code." });
        }
        return BadRequest("Invalid email format.");
    }

    /// <summary>
    /// Verifies the provided OTP against the stored code for the email.
    /// </summary>
    [HttpPost("verify-otp")]
    public IActionResult VerifyOtp([FromBody] OtpVerification verification)
    {
        if (_otpService.VerifyOtp(verification.Email, verification.Otp))
        {
            return Ok(new { message = "Authentication successful!" });
        }
        return Unauthorized();
    }
}