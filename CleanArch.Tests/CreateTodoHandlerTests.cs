using AutoMapper;
using CleanArch.Application.Handlers;
using CleanArch.Infrastructure.Data;
using CleanArch.Infrastructure.Repositories;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace CleanArch.Tests
{
    public class CreateTodoHandlerTests
    {
        private readonly IMapper _mapper;

        public CreateTodoHandlerTests()
        {
            //var mockGlobalConfiguration = new Mock<IGlobalConfiguration>();
            //var mockLoggerFactory = new Mock<ILoggerFactory>();
            var loggerFactory = new NullLoggerFactory();
            //var config = new MapperConfiguration(cfg => cfg.AddProfile(new MappingProfile()), mockLoggerFactory);

            //var config = new MapperConfiguration(cfg =>
            //{
            //    // Register your mapping profiles
            //    cfg.AddProfile<YourMappingProfile>();
            //}, mockGlobalConfiguration.Object, mockLoggerFactory.Object);

            //var config = new MapperConfiguration(cfg =>
            //{
            //    cfg.AddProfile<MappingProfile>();
            //}, mockLoggerFactory.Object);

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            }, loggerFactory);

            _mapper = config.CreateMapper();
        }

        [Fact]
        public async Task Handle_Should_Add_Todo_To_Database()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TodoTestDb")
                .Options;

            using var context = new ApplicationDbContext(options);
            var repo = new TodoRepository(context);
            var handler = new CreateTodoHandler(repo, _mapper);

            var command = new CreateTodoCommand("Test Todo", "Test Description");

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Todo", result.Title);
            Assert.False(result.IsCompleted);
        }
    }
}
