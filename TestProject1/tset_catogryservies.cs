//using static System.Runtime.InteropServices.JavaScript.JSType;



//namespace TestProject1

//{

//    using AutoMapper;

//    using ecomerce.domain.entity;

//    using ecomerce.domain.interfac;

//    //using ecommerce.application.dto.catogry;

//    //using ecommerce.application.servies.implmentaion;

//    using global::ecommerce.application.dto.catogry;

//    using global::ecommerce.application.servies.implmentaion;

//    using Moq;

//    using Stripe.Billing;

//    using System;

//    using System.Collections.Generic;

//    using System.Linq;

//    using System.Text;

//    using System.Threading.Tasks;

//    using System.Timers;

//    using Xunit;



//    namespace ecommerce.application.testing

//    {

//        public class tset_catogryservies

//        {

//            private readonly Mock<iGenraic<Catogry>> _mockgenaric;

//            private readonly Mock<IMapper> _mockmapper;

//            private catogryservies _servies;

//            public tset_catogryservies()

//            {

//                _mockgenaric = new Mock<iGenraic<Catogry>>();

//                _mockmapper = new Mock<IMapper>();

//                _servies = new catogryservies(_mockgenaric.Object, _mockmapper.Object);

//            }

//            [Fact]

//            public async Task Add_test()

//            {

//                var dto = new createcatogry { Name = "catogry1" };

//                var catogry1 = new Catogry { Name = "catogry1" };



//                _mockmapper.Setup(e => e.Map<Catogry>(dto)).Returns(catogry1);

//                _mockgenaric.Setup(e => e.addasynac(catogry1)).ReturnsAsync(catogry1);

//                var result = await _servies.addasynac(dto);



//                Assert.True(result.Success);

//                Assert.Equal("sucess", result.Message);





//            }

//            [Fact]

//            public async Task Remove_test_true()

//            {

//                var id = Guid.NewGuid();

//                _mockgenaric.Setup(e => e.dletaeasync(id)).ReturnsAsync(true);

//                var result = await _servies.dletaeasync(id);

//                Assert.True(result.Success);

//                Assert.Equal("is dleated", result.Message);

//                _mockgenaric.Verify(e => e.dletaeasync(id), Times.Once);



//            }

//            [Fact]

//            public async Task Remove_test_false()
//            {
//                var id = Guid.NewGuid();

//                _mockgenaric.Setup(e => e.dletaeasync(id)).ReturnsAsync(false);

//                var result = await _servies.dletaeasync(id);

//                Assert.False(result.Success);

//                Assert.Equal("failed", result.Message);

//                _mockgenaric.Verify(e => e.dletaeasync(id), Times.Once);
//            }

//            [Fact]

//            public async Task getall()
//            {

//                var dto = new List<GetCatogry> { new GetCatogry { Name = "catogry1" } };

//                var catogry1 = new List<Catogry> { new Catogry { Name = "catogry1" } };

//                _mockgenaric.Setup(e => e.GetallAsync()).ReturnsAsync(catogry1);

//                _mockmapper.Setup(e => e.Map<IEnumerable<GetCatogry>>(catogry1)).Returns(dto);

//                var result = await _servies.GetallAsync();

//                Assert.Single(result);

//                Assert.Equal("catogry1", result.First().Name);

//            }

//            [Fact]

//            public async Task getbyid()

//            {

//                var dto = new GetCatogry {  Name = "catogry1"  };

//                var catogry1 = new Catogry { Name = "catogry1" };

//                var id = Guid.NewGuid();

//                _mockgenaric.Setup(e => e.GetByIdAsync(id)).ReturnsAsync(catogry1);

//                _mockmapper.Setup(e => e.Map<GetCatogry>(catogry1)).Returns(dto);

//                var result = await _servies.GetByIdAsync(id);
//                Assert.NotNull(result);

//                Assert.Equal("catogry1", result.Name);

//            }
//            [Fact]

//            public async Task update_true()
//            {
//                var dto = new updatecatogry { Name = "catogry1" };

//                var catogry1 = new Catogry { Name = "catogry1" };

//                _mockmapper.Setup(e => e.Map<Catogry>(dto)).Returns(catogry1);

//                _mockgenaric.Setup(e => e.updateasynac(catogry1)).ReturnsAsync(true);
//                var result = await _servies.updateasynac(dto);
//                Assert.True(result.Success);
//                Assert.Equal("sucess update", result.Message);

//            }

//            [Fact]

//            public async Task update_false()
//            {
//                var dto = new updatecatogry { Name = "catogry1" };

//                var catogry1 = new Catogry { Name = "catogry1" };

//                _mockmapper.Setup(e => e.Map<Catogry>(dto)).Returns(catogry1);

//                _mockgenaric.Setup(e => e.updateasynac(catogry1)).ReturnsAsync(false);
//                var result = await _servies.updateasynac(dto);



//                Assert.False(result.Success);

//                Assert.Equal("failed", result.Message);

//            }

//        }



//    }



//}
