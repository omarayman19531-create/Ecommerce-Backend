//using AutoMapper;
//using ecomerce.domain.entity.identity;
//using ecomerce.domain.interfac.Authentaication;
//using ecommerce.application.dto;
//using ecommerce.application.dto.Identity;
//using ecommerce.application.servies.implmentaion.Autentaication;
//using ecommerce.application.servies.interfacee.Logging;
//using ecommerce.application.Validation.Authentaication;
//using ecommerce.application.Validation.interfac;
//using FluentValidation;
//using Moq;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace TestProject1
//{
//    public class test_authantication
//    {
//        private readonly Mock<IUserMangment> mangmentMock;
//        private readonly Mock<IRoleMangment> roleMock;
//        private readonly Mock<ItokenMangment>tokenMock ;
//        private readonly Mock<IAppLogger<Authentication>> loggerMock;
//        private readonly Mock<IMapper> _MockMpper;
//        private readonly Mock<IvalidationServies> ValidationMock;
//        private readonly Mock<IValidator<CreateUser>> CreateMock;
//        private readonly Mock<IValidator<LoginUser>> LoginMock;
//        private readonly Authentication authentication;
//        public test_authantication()
//        {
//            mangmentMock=new Mock<IUserMangment>();
//            roleMock=new Mock<IRoleMangment>(); 
//            tokenMock=new Mock<ItokenMangment>();
//            loggerMock = new Mock<IAppLogger<Authentication>>();
//            _MockMpper = new Mock<IMapper>();
//            ValidationMock = new Mock<IvalidationServies>();
//            CreateMock=new Mock<IValidator<CreateUser>>();
//            LoginMock = new Mock<IValidator<LoginUser>>();
//            authentication = new Authentication(mangmentMock.Object, tokenMock.Object, roleMock.Object,
//                loggerMock.Object, _MockMpper.Object, CreateMock.Object, LoginMock.Object, ValidationMock.Object);
//        }

//        [Fact]
//        public async Task tset_CreateUser()
//        {
//            var user = new CreateUser { FullName = "omarayman", Email = "omarayman@gmail.com", Passowerd = "omar123123"
//                , ConfirmPassowerd = "omar123123" };
//            IValidator<CreateUser> createvailid = new CreateUserValid();
//            ValidationMock.Setup( a =>  a.ValidationAsynac(user, createvailid)).ReturnsAsync(new serviesresponce(true, "sucess"));

//    var x=  _MockMpper.Setup(b => b.Map<AppUser>(user)).Returns((new AppUser
//            {
//                fullname = "omarayman",
//                Email = "omarayman@gmail.com",
//            }));


//            mangmentMock
//           .Setup(x => x.CreateUser(
//               It.IsAny<AppUser>(),
//               It.IsAny<string>()))
//           .ReturnsAsync(true);
//            mangmentMock.Setup(c => c.GetUserByEamil(It.IsAny<>)).ReturnsAsync(new AppUser { Email= "omarayman@gmail.com" });








//        }


























//    }
//}
