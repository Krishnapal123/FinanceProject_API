using FinEaseIndia.Models;
using FinEaseIndia.MongoDbContext;
using Management.Properties.AESCrypto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using System.Net;
using System.Net.Mail;

namespace FinEaseIndia.Controllers
{
    //[Authorize]
    [ApiController]
    public class LoanController : ControllerBase
    {
        private readonly MongoContext _context;
        private readonly IConfiguration _configuration;
        private readonly TokenService _tokenService;
        public LoanController(MongoContext context, IConfiguration configuration, TokenService tokenService)
        {
            _context = context;
            _configuration = configuration;
            _tokenService = tokenService;
        }

        [AllowAnonymous]
        [Route("api/Loan/Register")]
        [HttpPost]
        public async Task<IActionResult> Register([FromBody] User model)
        {
            try
            {
                var userCollection = _context.Users;

                var existingUser = userCollection.Find(u => u.Email == model.Email).FirstOrDefault();
                if (existingUser != null)
                {
                    return BadRequest(new { Message = "Email already registered." });
                }
                // Hash password
                string passwordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);

                var newUser = new User
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    PhoneNumber = model.PhoneNumber,
                    Email = model.Email,
                    Address = model.Address,
                    Password = passwordHash,
                    //Role = string.IsNullOrEmpty(model.Role) ? "User" : model.Role,
                    Role = "User",
                    CreatedDate = DateTime.UtcNow,  
                    ModifiedDate = DateTime.UtcNow,
                   
                };

                await userCollection.InsertOneAsync(newUser);

                return Ok(new
                {
                    Message = "User registered successfully!",
                    User = newUser
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "An error occurred while registering the user.",
                    Error = ex.Message
                });
            }
        }


        //[Route("api/Loan/Login")]
        //[HttpPost]
        //public async Task<IActionResult> Login(string Email, string Password)
        //{
        //    try
        //    {
        //        var user = await _context.Users.Find(u => u.Email == Email).FirstOrDefaultAsync();
        //        string message = "";

        //        if (user == null)
        //        {
        //            message = "Email not found";
        //            return Ok(new { message });
        //        }
        //        else if (!BCrypt.Net.BCrypt.Verify(Password, user.Password))
        //        {
        //            message = "Invalid password";
        //            return Ok(new { message });
        //        }
        //        else
        //        {
        //            var secureToken = TokenService.GenerateToken(user.Email, user.Role);

        //            message = user.Role?.ToLower() == "admin" ? "Admin login successful!": "User login successful!";

        //            return Ok(new
        //            {
        //                message,
        //                role = user.Role,
        //                token = secureToken,
        //                user
        //            });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { Message = "Error during login", Error = ex.Message });
        //    }
        //}
        [AllowAnonymous]
        [Route("api/Loan/Login")]
        [HttpPost]
        public async Task<IActionResult> Login(string Email, string Password)
        {
            try
            {
                var user = await _context.Users.Find(u => u.Email == Email).FirstOrDefaultAsync();

                if (user == null)
                    return Ok(new { message = "Email not found" });

                if (!BCrypt.Net.BCrypt.Verify(Password, user.Password))
                    return Ok(new { message = "Invalid password" });

                var token = _tokenService.GenerateToken(user);

                return Ok(new
                {
                    message = "Login successful",
                    role = user.Role,
                    token = token,
                    user
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Error during login", Error = ex.Message });
            }
        }

        [AllowAnonymous]
        [Route("api/Loan/EditUser")]
        [HttpPut]
        public async Task<IActionResult> EditUser(string id, [FromBody] UserDTO model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                    return BadRequest("Id is required");

                if (model == null)
                    return BadRequest("Request body is required");

                var filter = Builders<User>.Filter.Eq(x => x.Id, id);

                var updates = new List<UpdateDefinition<User>>();

                if (!string.IsNullOrWhiteSpace(model.FirstName))
                    updates.Add(Builders<User>.Update.Set(x => x.FirstName, model.FirstName));

                if (!string.IsNullOrWhiteSpace(model.LastName))
                    updates.Add(Builders<User>.Update.Set(x => x.LastName, model.LastName));

                if (!string.IsNullOrWhiteSpace(model.Address))
                    updates.Add(Builders<User>.Update.Set(x => x.Address, model.Address));


                updates.Add(Builders<User>.Update.Set(x => x.ModifiedDate, DateTime.UtcNow));
                updates.Add(Builders<User>.Update.Set(x => x.ModifiedBy, model.ModifiedBy?? "System"));

                if (!updates.Any())
                    return BadRequest("No fields provided for update");

                var updateDefinition = Builders<User>.Update.Combine(updates);

                var result = await _context.Users.UpdateOneAsync(filter, updateDefinition);

                if (result.MatchedCount == 0)
                    return NotFound("Project not found");

                return Ok(new
                {
                    message = "User Updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Error while updating user.",
                    Error = ex.Message
                });
            }
        }



        [Route("api/Loan/GetAllUsers")]
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var userCollection = _context.Users;

                var users = await userCollection.Find(_ => true).ToListAsync();

                if (users == null || users.Count == 0)
                {
                    return NotFound(new { Message = "No users found." });
                }

                var result = users.Select(u => new
                {
                    u.Id,
                    u.FirstName,
                    u.LastName,
                    u.PhoneNumber,
                    u.Email,
                    u.Address,
                    u.Role,
                    u.CreatedDate,
                    u.ModifiedDate
                });

                return Ok(new
                {
                    Message = "Users retrieved successfully!",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "An error occurred while retrieving users.",
                    Error = ex.Message
                });
            }
        }

        [AllowAnonymous]
        [Route("api/Loan/CreateLoan")]
        [HttpPost]
        public async Task<IActionResult> CreateLoan([FromBody] ApplyForLoan loan)
        {
            try
            {
                if (loan == null)
                    return BadRequest("Loan details are required.");

                if (string.IsNullOrWhiteSpace(loan.EmailAddress) || loan.EmailAddress == "")
                {
                    return BadRequest("Email Address cannot be empty or whitespace.");
                }

                await _context.applyloan.InsertOneAsync(loan);

                return Ok(new
                {
                    Message = "Loan application submitted successfully!",
                    Data = loan
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while creating the loan.", Error = ex.Message });
            }
        }


        [Route("api/Loan/GetAllLoans")]
        [HttpGet]
        public async Task<IActionResult> GetAllLoans()
        {
            try
            {
                // Fetch all loan documents from MongoDB
                var loans = await _context.applyloan.Find(_ => true).ToListAsync();

                if (loans == null || loans.Count == 0)
                {
                    return NotFound(new { Message = "No loan applications found." });
                }

                // Map Mongo model to DTO
                var loanDtos = loans.Select(l => new ApplyForLoanDto
                {
                    Id = l.Id ?? string.Empty,
                    FullName = l.FullName,
                    PhoneNumber = l.PhoneNumber,
                    EmailAddress = l.EmailAddress,
                    AlternateContactNumber = l.AlternateContactNumber,
                    LoanType = l.LoanType,
                    LoanAmount = l.LoanAmount,
                    MonthlyIncome = l.MonthlyIncome,
                    CurrentAddress = l.CurrentAddress,
                    LoanPurpose = l.LoanPurpose,
                    EmploymentType = l.EmploymentType,
                    StatusId = l.StatusId,
                    Seen = l.Seen,
                    CreatedDate = l.CreatedDate
                }).ToList();

                return Ok(new
                {
                    Message = "Loan applications retrieved successfully!",
                    Data = loanDtos
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "An error occurred while retrieving loan applications.",
                    Error = ex.Message
                });
            }
        }


        [Route("api/Loan/AddLoanSolution")]
        [HttpPost]
        public async Task<IActionResult> AddLoanSolution([FromBody] LoanSolution solution)
        {
            try
            {
                if (solution == null)
                    return BadRequest("Loan solution data is required.");

                solution.CreatedDate = DateTime.UtcNow;
                solution.ModifiedDate = DateTime.UtcNow;

                await _context.loanSolutions.InsertOneAsync(solution);
                return Ok(new
                {
                    Message = "Loan solution added successfully!",
                    Data = solution
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while adding the loan solution.", Error = ex.Message });
            }
        }

        [AllowAnonymous]
        [Route("api/Loan/GetAllLoanSolutions")]
        [HttpGet]
        public async Task<IActionResult> GetAllLoanSolutions()
        {
            try
            {
                var solutions = await _context.loanSolutions.Find(_ => true).ToListAsync();

                if (solutions == null || !solutions.Any())
                    return NotFound("No loan solutions found.");

                return Ok(new
                {
                    Message = "Loan solutions retrieved successfully!",
                    Data = solutions
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching loan solutions.", Error = ex.Message });
            }
        }               


        [Route("api/Loan/AddFinancialInsight")]
        [HttpPost]
        public async Task<IActionResult> AddFinancialInsight([FromBody] FinancialInsight insight)
        {
            try
            {
                if (insight == null)
                    return BadRequest("Financial insight data is required.");

                insight.CreatedDate = DateTime.UtcNow;

                await _context.financialInsights.InsertOneAsync(insight);

                return Ok(new
                {
                    Message = "Financial insight added successfully!",
                    Data = insight
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while adding the financial insight.", Error = ex.Message });
            }
        }

        [AllowAnonymous]
        [Route("api/Loan/GetAllInsights")]
        [HttpGet]
        public async Task<IActionResult> GetAllInsights()
        {
            try
            {
                var insights = await _context.financialInsights.Find(_ => true).ToListAsync();
                return Ok(insights);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while retrieving financial insights.", Error = ex.Message });
            }
        }

        [AllowAnonymous]
        [Route("api/Loan/AddContact")]
        [HttpPost]
        public async Task<IActionResult> AddContact([FromBody] ContactUs contact)
        {
            try
            {
                if (contact == null)
                    return BadRequest("Contact details are required.");

                contact.Seen = false; // force override
                contact.StatusId = 1;
                contact.CreatedDate = DateTime.UtcNow;

                // Insert contact form data into MongoDB
                await _context.contactUs.InsertOneAsync(contact);

                // Prepare email subject
                string subject = "New Contact Form Submission - FinEase";

                DataService dataService = new DataService();
                bool emailSent = dataService.SendContactFormEmail(_configuration, subject, contact);

                return Ok(new
                {
                    Message = "Contact form submitted successfully!",
                    EmailSent = emailSent,
                    Data = contact
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "An error occurred while submitting the contact form.",
                    Error = ex.Message
                });
            }
        }


        [Route("api/Loan/GetAllContacts")]
        [HttpGet]
        public async Task<IActionResult> GetAllContacts()
        {
            try
            {
                var contacts = await _context.contactUs.Find(_ => true).ToListAsync();

                if (contacts == null || contacts.Count == 0)
                {
                    return NotFound(new { Message = "No contact records found." });
                }

                var contactDtos = contacts.Select(c => new ContactUsDto
                {
                    Id = c.Id ?? string.Empty,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    EmailAddress = c.EmailAddress,
                    PhoneNumber = c.PhoneNumber,
                    LoanTypeOfInterest = c.LoanTypeOfInterest,
                    Message = c.Message,
                    StatusId = c.StatusId,
                    Seen = c.Seen,
                    CreatedDate = c.CreatedDate,
                    ModifiedDate = c.ModifiedDate
                }).ToList();

                return Ok(new
                {
                    Message = "Contact records retrieved successfully!",
                    Data = contactDtos
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "An error occurred while retrieving contact records.",
                    Error = ex.Message
                });
            }
        }

        [Authorize(Roles ="Admin")]
        [Route("api/Loan/UpdateContactStatus")]
        [HttpPut]
        public async Task<IActionResult> UpdateContactStatus([FromQuery] string contactId)
        {
            try
            {
                if (string.IsNullOrEmpty(contactId))
                    return BadRequest("ContactId cannot be null or empty.");

                var contact = await _context.contactUs.Find(c => c.Id == contactId).FirstOrDefaultAsync();

                if (contact == null)
                    return NotFound("Contact not found.");

                var update = Builders<ContactUs>.Update
                    .Set(c => c.Seen, true)
                    .Set(c => c.ModifiedDate, DateTime.UtcNow)
                    .Set(c => c.ModifiedBy, "Admin");

                await _context.contactUs.UpdateOneAsync(c => c.Id == contactId, update);

                return Ok(new
                {
                    message = "Contact marked as seen successfully.",
                    contact = contactId,
                    seen = true
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating contact seen status: {ex.Message}");
            }
        }

        [Authorize(Roles = "Admin")]
        [Route("api/Loan/UpdateStatusofLoan")]
        [HttpPut]
        public async Task<IActionResult> UpdateStatusofLoan([FromQuery] string LoanId)
        {
            try
            {
                if (string.IsNullOrEmpty(LoanId))
                    return BadRequest("LoanId cannot be null or empty.");

                var contact = await _context.applyloan.Find(x=>x.Id== LoanId).FirstOrDefaultAsync();

                if (contact == null)
                    return NotFound("Contact not found.");

                var update = Builders<ApplyForLoan>.Update
                    .Set(c => c.Seen, true)
                    .Set(c => c.ModifiedDate, DateTime.UtcNow)
                    .Set(c => c.ModifiedBy, "Admin");

                await _context.applyloan.UpdateOneAsync(c => c.Id == LoanId, update);

                return Ok(new
                {
                    message = "Loan marked as seen successfully.",
                    email = LoanId,
                    seen = true
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating loan seen status: {ex.Message}");
            }
        }


       
        [Route("api/Loan/GetAllContactStatuses")]
        [HttpGet]
        public async Task<IActionResult> GetAllContactStatuses()
        {
            try
            {
                var statuses = await _context.contactstatus.Find(_ => true).ToListAsync();

                if (statuses == null || statuses.Count == 0)
                {
                    return NotFound(new { Message = "No status records found." });
                }

                var statusDtos = statuses.Select(s => new ContactStatusMaster
                {
                    Id = s.Id,
                    StatusName = s.StatusName
                }).ToList();

                return Ok(new
                {
                    Message = "Contact statuses retrieved successfully!",
                    Data = statusDtos
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "An error occurred while retrieving contact statuses.",
                    Error = ex.Message
                });
            }
        }

        [Authorize(Roles = "Admin")]
        [Route("api/Loan/UpdateStatus")]
        [HttpPut]
        public async Task<IActionResult> UpdateStatus([FromQuery] string contactId, [FromBody] UpdateStatusRequestForAdmin request)
        {
            try
            {
                // 1️⃣ Find the ContactUs record
                var contact = await _context.contactUs.Find(c => c.Id == contactId).FirstOrDefaultAsync();
                if (contact == null)
                    return NotFound(new { message = "Contact not found." });

                var status = await _context.contactstatus.Find(s => s.Id == request.StatusId).FirstOrDefaultAsync();
                if (status == null)
                    return BadRequest(new { message = "Invalid StatusId provided." });

                var update = Builders<ContactUs>.Update
                    .Set(c => c.StatusId, request.StatusId)
                    //.Set(c => c.Seen, request.Seen)
                    .Set(c => c.ModifiedDate, DateTime.UtcNow)
                    .Set(c => c.ModifiedBy, "Admin");

                await _context.contactUs.UpdateOneAsync(c => c.Id == contactId, update);

                return Ok(new
                {
                    message = "Status updated successfully.",
                    contactId = contactId,
                    newStatusId = request.StatusId,
                    newStatusName = status.StatusName
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [Route("api/Loan/UpdateApplyLoanStatus")]
        [HttpPut]
        public async Task<IActionResult> UpdateApplyLoanStatus([FromQuery] string LoanId, [FromBody] UpdateStatusRequestForAdmin request)
        {
            try
            {
                var applyLoan = await _context.applyloan.Find(a => a.Id == LoanId).FirstOrDefaultAsync();
                if (applyLoan == null)
                    return NotFound(new { message = "ApplyLoan record not found." });

                var status = await _context.contactstatus.Find(s => s.Id == request.StatusId).FirstOrDefaultAsync();
                if (status == null)
                    return BadRequest(new { message = "Invalid StatusId provided." });

                var update = Builders<ApplyForLoan>.Update
                    .Set(a => a.StatusId, request.StatusId)
                    //.Set(a => a.Seen, request.Seen)
                    .Set(a => a.ModifiedDate, DateTime.UtcNow)
                    .Set(a => a.ModifiedBy, "Admin");

                await _context.applyloan.UpdateOneAsync(a => a.Id == LoanId, update);

                return Ok(new
                {
                    message = "ApplyLoan status updated successfully.",
                    applyLoanId = LoanId,
                    newStatusId = request.StatusId,
                    newStatusName = status.StatusName
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }


        //[Route("api/Loan/UpdateStatus/{id}")]
        //[HttpPut]
        //public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusRequestForAdmin request)
        //{
        //    try
        //    {
        //        var contact = await _context.contactstatus.Find(c => c.Id == id).FirstOrDefaultAsync();

        //        if (contact == null)
        //            return NotFound(new { message = "Contact not found." });

        //        // Validate the status ID
        //        string statusName = request.StatusId switch
        //        {
        //            1 => "Pending",
        //            2 => "Followup",
        //            3 => "OnlySeen"
        //        };

        //        if (statusName == null)
        //            return BadRequest(new { message = "Invalid StatusId provided." });


        //        // Update StatusName and optionally Seen
        //        var update = Builders<ContactStatusMaster>.Update
        //            .Set(c => c.StatusName, statusName)
        //            .Set(c => c.ModifiedDate, DateTime.UtcNow);

        //        await _context.contactstatus.UpdateOneAsync(c => c.Id == id, update);


        //        return Ok(new
        //        {
        //            message = "Status updated successfully.",
        //            newStatusId = request.StatusId
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
        //    }
        //}


        //public async Task<IActionResult> AddContact([FromBody] ContactUs contact)
        //{
        //    try
        //    {
        //        if (contact == null)
        //            return BadRequest("Contact details are required.");

        //        contact.CreatedDate = DateTime.UtcNow;

        //        await _context.contactUs.InsertOneAsync(contact);

        //        return Ok(new
        //        {
        //            Message = "Contact form submitted successfully!",
        //            Data = contact
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { Message = "An error occurred while submitting the contact form.", Error = ex.Message });
        //    }
        //}

        [Route("api/Loan/AddFinancialPartner")]
        [HttpPost]
        public async Task<IActionResult> AddFinancialPartner([FromBody] FinancialPartner partner)
        {
            try
            {
                if (partner == null)
                    return BadRequest("Financial partner data is required.");

                partner.CreatedDate = DateTime.UtcNow;

                await _context.financialPartners.InsertOneAsync(partner);

                return Ok(new
                {
                    Message = "Financial partner added successfully!",
                    Data = partner
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while adding the financial partner.", Error = ex.Message });
            }
        }

        [AllowAnonymous]
        [Route("api/Loan/GetAllFinancialPartners")]
        [HttpGet]
        public async Task<IActionResult> GetAllFinancialPartners()
        {
            try
            {
                var partners = await _context.financialPartners.Find(_ => true).ToListAsync();
                return Ok(partners);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while retrieving financial partners.", Error = ex.Message });
            }
        }


        [AllowAnonymous]
        [HttpPost]       
        [Route("api/Loan/SendOtp")]
        public async Task<IActionResult> SendOtp([FromQuery] string email)
        {
            var user = await _context.Users.Find(x => x.Email == email).FirstOrDefaultAsync();

            if (user == null)
                return NotFound("User not found");

            var otp = new Random().Next(100000, 999999).ToString();

            var update = Builders<User>.Update.Set(x => x.ResetOtp, otp).Set(x => x.OtpExpiry, DateTime.UtcNow.AddMinutes(10));

            await _context.Users.UpdateOneAsync(x => x.Email == email, update);

            await SendEmailofForgetPassword(email, otp);

            return Ok("OTP sent successfully");
        }

        [AllowAnonymous]
        [HttpPost]        
        [Route("api/Loan/ResetPassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPassword model)
        {
            var user = await _context.Users.Find(x => x.Email == model.Email).FirstOrDefaultAsync();
            if (user == null)
                return NotFound("User not found");

            if (string.IsNullOrEmpty(user.ResetOtp) || user.ResetOtp.Trim() != model.Otp?.Trim() || user.OtpExpiry < DateTime.UtcNow)
            {
                return BadRequest("Invalid or expired OTP");
            }

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);

            var update = Builders<User>.Update
                .Set(x => x.Password, hashedPassword)
                .Set(x => x.ResetOtp, null)
                .Set(x => x.OtpExpiry, null);

            await _context.Users.UpdateOneAsync(x => x.Email == model.Email, update);

            return Ok("Password reset successfully");

        }

        private async Task SendEmailofForgetPassword(string email, string otp)
        {
            var host = _configuration["SmtpSettings:Host"];
            var port = int.Parse(_configuration["SmtpSettings:Port"]);
            var fromEmail = _configuration["SmtpSettings:Email"];
            var password = _configuration["SmtpSettings:Password"];
            var enableSsl = bool.Parse(_configuration["SmtpSettings:EnableSsl"]);

            var smtp = new SmtpClient(host)
            {
                Port = port,
                Credentials = new NetworkCredential(fromEmail, password),
                EnableSsl = enableSsl
            };

            var message = new MailMessage();
            message.From = new MailAddress(fromEmail);
            message.Subject = "Password Reset OTP";
            message.Body = $"You must confirm your identity using the one-time pass code : {otp}" +
                $"\r\n\r\nNote : This code will expire in 10 minutes.\r\n\r\nSincerely,\r\nRecruiting Team\r\nFinEaseIndia";
            message.To.Add(email);

            await smtp.SendMailAsync(message);
        }
    }
}
