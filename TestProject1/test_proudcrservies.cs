//using AutoMapper;
//using ecomerce.domain.entity;
//using ecomerce.domain.interfac;
//using ecommerce.application.dto.catogry;
//using ecommerce.application.dto.product;
//using ecommerce.application.servies.implmentaion;
//using Moq;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace TestProject1
//{
//    public class test_proudcrservies
//    {

//        private readonly Mock<iGenraic<Proudct>> _mockgenaric;

//        private readonly Mock<IMapper> _mockmapper;

//        private proudctservies _servies;

//        public test_proudcrservies()

//        {

//            _mockgenaric = new Mock<iGenraic<Proudct>>();

//            _mockmapper = new Mock<IMapper>();

//            _servies = new proudctservies(_mockgenaric.Object, _mockmapper.Object);
//        }


//        [Fact]

//        public async Task Add_test_true()
//        {
//            var dto = new createproducts { Name = "proudct1",price=1000,Describition="good",qualty=1 };

//            var proudct1 = new  Proudct { Name = "proudct1" };
//            _mockmapper.Setup(e => e.Map<Proudct>(dto)).Returns(proudct1);

//            _mockgenaric.Setup(e => e.addasynac(proudct1)).ReturnsAsync(proudct1);

//            var result = await _servies.addasynac(dto);

//            Assert.True(result.Success);

//            Assert.Equal("sucess", result.Message);
//        }
//        [Fact]

//        public async Task Remove_test_true()

//        {

//            var id = Guid.NewGuid();

//            _mockgenaric.Setup(e => e.dletaeasync(id)).ReturnsAsync(true);

//            var result = await _servies.dletaeasync(id);

//            Assert.True(result.Success);

//            Assert.Equal("proudcted is dleated", result.Message);

//            _mockgenaric.Verify(e => e.dletaeasync(id), Times.Once);



//        }

//        [Fact]

//        public async Task Remove_test_false()
//        {
//            var id = Guid.NewGuid();

//            _mockgenaric.Setup(e => e.dletaeasync(id)).ReturnsAsync(false);

//            var result = await _servies.dletaeasync(id);

//            Assert.False(result.Success);

//            Assert.Equal("failed to dleated", result.Message);

//            _mockgenaric.Verify(e => e.dletaeasync(id), Times.Once);
//        }

//        [Fact]

//        public async Task getall()
//        {

//            var dto = new List<Getproudct> { new Getproudct { Name = "proudct1" } };

//            var proudct1 = new List<Proudct> { new Proudct { Name = "proudct1" } };

//            _mockgenaric.Setup(e => e.GetallAsync()).ReturnsAsync(proudct1);

//            _mockmapper.Setup(e => e.Map<IEnumerable<Getproudct>>(proudct1)).Returns(dto);

//            var result = await _servies.GetallAsync();

//            Assert.Single(result);

//            Assert.Equal("proudct1", result.First().Name);

//        }

//        [Fact]

//        public async Task getbyid()
//        {
//            var dto = new List<Getproudct> { new Getproudct { Name = "proudct1" } };

//            var proudct1 = new Proudct { Name = "proudct1" };

//            var id = Guid.NewGuid();

//            _mockgenaric.Setup(e => e.GetByIdAsync(id)).ReturnsAsync(proudct1);

//            _mockmapper.Setup(e => e.Map<IEnumerable<Getproudct>>(proudct1)).Returns(dto);

//            var result = await _servies.GetByIdAsync(id);
//            Assert.Single(result);

//            Assert.Equal("proudct1", result.First().Name);

//        }
//        [Fact]

//        public async Task update_true()
//        {
//            var dto = new updateproducts { Name = "proudct1" };

//            var proudct1 = new Proudct { Name = "proudct1" };

//            _mockmapper.Setup(e => e.Map<Proudct>(dto)).Returns(proudct1);

//            _mockgenaric.Setup(e => e.updateasynac(proudct1)).ReturnsAsync(true);
//            var result = await _servies.updateasynac(dto);
//            Assert.True(result.Success);
//            Assert.Equal("sucess", result.Message);

//        }

//        [Fact]

//        public async Task update_false()
//        {
//            var dto = new updateproducts { Name = "proudct1" };

//            var proudct1 = new Proudct { Name = "proudct1" };

//            _mockmapper.Setup(e => e.Map<Proudct>(dto)).Returns(proudct1);

//            _mockgenaric.Setup(e => e.updateasynac(proudct1)).ReturnsAsync(false);
//            var result = await _servies.updateasynac(dto);
//            Assert.False(result.Success);
//            Assert.Equal("failed", result.Message);
//        }
//    }
//}
