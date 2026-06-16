using AutoMapper;
using ecomerce.domain.entity.identity;
using ecomerce.domain.interfac.Authentaication;
using ecommerce.application.dto;
using ecommerce.application.dto.Identity;
using ecommerce.application.servies.interfacee.Authantication;
using ecommerce.application.servies.interfacee.Logging;
using ecommerce.application.Validation.interfac;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using MimeKit;
using System.Net.Mail;
using System.Security.Claims;
using System.Security.Cryptography;


namespace ecommerce.application.servies.implmentaion.Autentaication
{
    public class Authentication : IAuthentacionServies
    {
        
        IUserMangment userMangment;
        ItokenMangment tokenMangment;
        IRoleMangment roleMangment;
        IAppLogger<Authentication> logger;
        IMapper mapper;
        IValidator<CreateUser> createuservalid;
        IValidator<LoginUser> loginuservaild;
        IvalidationServies validationServies;
        


        public Authentication( IUserMangment _userMangment,ItokenMangment _tokenMangment,
            IRoleMangment _roleMangment,IAppLogger<Authentication>_logger,IMapper _mapper
            ,IValidator<CreateUser>_create,IValidator<LoginUser>_login,IvalidationServies _validationServies)
        {
            userMangment=_userMangment;
            roleMangment=_roleMangment;
            tokenMangment=_tokenMangment;
            logger=_logger;
            mapper=_mapper;
            createuservalid=_create;
            loginuservaild=_login;
            validationServies=_validationServies;
        }
        public async Task<serviesresponce> CreateUser(CreateUser user)
        {
            var validation = await validationServies.ValidationAsynac(user, createuservalid);

            if (!validation.Success) return validation;

            var map = mapper.Map<AppUser>(user);
            map.UserName=user.Email;
            var result = await userMangment.CreateUser(map, user.Passowerd);

            if (!result)
                return new serviesresponce(false,"email adress might be aleardy or accuer error");
            var _user = await userMangment.GetUserByEamil(map.Email);
            if (user == null)
            {
                return new serviesresponce(false, "not found");
            }
            else
            {
                if (user.Email.EndsWith("@company12.com"))
                {
                    bool role = await roleMangment.AddUserRole(_user, "Admin");
                    if (!role)
                    {
                        bool remove = await userMangment.RemoveUserByEamil(user.Email);
                        if (!remove)
                        {
                            logger.LogErrors(new Exception($"faild to remove email as {user.Email}"), "error accuerd");
                            return new serviesresponce(false, "daild to create account");
                        }
                    }

                }
                else
                {
                    bool role = await roleMangment.AddUserRole(_user, "User");
                    if (!role)
                    {
                        bool remove = await userMangment.RemoveUserByEamil(user.Email);
                        if (!remove)
                        {
                            logger.LogErrors(new Exception($"faild to remove email as {user.Email}"), "error accuerd");
                            return new serviesresponce(false, "daild to create account");
                        }
                    }
                }
            }
           
            return new serviesresponce(true, "succes to create account");


        }

        public async Task<LoginResponce> LoginUser(LoginUser login)
        {

            var validation = await validationServies.ValidationAsynac(login,loginuservaild);
            if (!validation.Success) return new LoginResponce(message: validation.Message);
            var map = mapper.Map<AppUser>(login);
            map.Email=login.Email;
            bool result = await userMangment.LoginUser(login.Email, login.Passowerd);
            if(!result) return new LoginResponce(message:"email not found or invalid credainl");
            var user = await userMangment.GetUserByEamil(login.Email);
            var claim = await userMangment.GetUserclaims(login.Email);
            string token =  tokenMangment.GenrateToken(claim); 
            string refreshtoken = tokenMangment.GetRefreshToken(); 

            int savetoken = await tokenMangment.AddRefreshToken(user.Id, refreshtoken);
            return savetoken <=0 ? new LoginResponce(message: "internal error accuerd") :
                new LoginResponce(true, "sucess", refreshtoken, token);


        }

        public async Task<LoginResponce> ReviveToken(string Refreshtoken)
        {

            var validationtoken = await tokenMangment.VailidateRefreshToken(Refreshtoken);

            if (!validationtoken) return new LoginResponce(message: "invalid token");

            var userid = await tokenMangment.GetUserIdByRefreshToken(Refreshtoken);
            AppUser? user = await userMangment.GetUserById(userid);
            if (user==null) return new LoginResponce(message:"UserNot Found");
            var claims = await userMangment.GetUserclaims(user.Email);
            var token =  tokenMangment.GenrateToken(claims);
            var refreshtoken = tokenMangment.GetRefreshToken();
            await tokenMangment.UpdateRefreshToken(userid, refreshtoken);
            return new LoginResponce(true, "success", refreshtoken, token);

        }
    public async Task<List<Claim>>getclaims(string token)
        {
            var x = tokenMangment.GetUserClaimFromToken(token);
            return x;
            
        }
        public async Task<serviesresponce> rsetpassowerd(string gemail)
        {
            var user = await userMangment.GetUserByEamil(gemail);
            if (user == null)
            {
                return new serviesresponce(false, "not found");
            }
            string token = Guid.NewGuid().ToString("N");
            var result =await userMangment.addrsettoken(token, user.Id.ToString());
            if(result==false)
            {
                return new serviesresponce(false, "error");
            }
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("MyEcommerce", "omarayman.19531@gmail.com"));
            message.To.Add(MailboxAddress.Parse(gemail));
            message.Subject = "change passowerd";
            var bodybuilder = new BodyBuilder
            {
                TextBody = $"https://localhost:7167/api/Authenatication/token?userId={user.Id}&token={token}"
            };
            message.Body = bodybuilder.ToMessageBody();

            using (var client = new MailKit.Net.Smtp.SmtpClient())
            {
                client.CheckCertificateRevocation = false;
                await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                await client.AuthenticateAsync("omarayman.19531@gmail.com", "wdar ecoj vtbt kzxv");
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }

            return new serviesresponce(true, "sucess");


        }

        public async Task<bool> checktoken(string token)
        {
            var result =await userMangment.checktoken(token);
            if(result==false)
            {
                return false;
            }
            return true;
            
        }

        public async Task<serviesresponce> updatepassowerd(ResetPasswordRequest resetPasswordRequest)
        {
            var result = await userMangment.updatepassowerd(resetPasswordRequest.NewPassword, resetPasswordRequest.Token);
            if(result==false)
            {
                return new serviesresponce(false, "failed to update passowerd");
            }
            return new serviesresponce(true, "sucess");
        }
    }
}
