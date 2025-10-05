using AutoMapper;
using CleanArch.Application.Handlers;
using CleanArch.Infrastructure.Data;
using CleanArch.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace CleanArch.Tests
{
    public class UnitTest1
    {
        [Fact]
        public async Task CreateTodoHandler_AddsTodo()
        {
            //var mockLoggerFactory = new Mock<ILoggerFactory>();

            var loggerFactory = new NullLoggerFactory();
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("TodoTestDb")
                .Options;
            using var db = new ApplicationDbContext(options);
            var repo = new TodoRepository(db);
            var mapperConfig = new MapperConfiguration(cfg => { cfg.AddProfile<MappingProfile>(); }, loggerFactory);
            var mapper = mapperConfig.CreateMapper();
            var handler = new CreateTodoHandler(repo, mapper);

            var cmd = new CreateTodoCommand("Test", "desc");
            var dto = await handler.Handle(cmd, CancellationToken.None);

            Assert.NotNull(dto);
            Assert.Equal("Test", dto.Title);
        }
    }
}