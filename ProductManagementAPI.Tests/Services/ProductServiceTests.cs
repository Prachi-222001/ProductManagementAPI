using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Moq;
using Xunit;

namespace ProductManagementAPI.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _repository;
        private readonly Mock<IMapper> _mapper;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _repository = new Mock<IProductRepository>();
            _mapper = new Mock<IMapper>();

            _service = new ProductService(
                _repository.Object,
                _mapper.Object);
        }

        [Fact]
        public async Task GetAllProducts_ShouldReturnProducts()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    ProductName = "Laptop"
                }
            };

            _repository.Setup(x => x.GetAllAsync())
                .ReturnsAsync(products);

            _mapper.Setup(x =>
                x.Map<IEnumerable<ProductResponseDto>>(products))
                .Returns(new List<ProductResponseDto>
                {
                    new ProductResponseDto
                    {
                        Id = 1,
                        ProductName = "Laptop"
                    }
                });

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.Single(result);
        }
    }
}