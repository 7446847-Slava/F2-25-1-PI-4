using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BLL.DTOs;
using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using PL.Controllers;
using Xunit;

namespace Tests.Controllers
{
    public class GroupsControllerTests
    {
        private readonly Mock<IGroupService> _mockGroupService;
        private readonly GroupsController _controller;

        public GroupsControllerTests()
        {
            _mockGroupService = new Mock<IGroupService>();
            
            _controller = new GroupsController(_mockGroupService.Object);
        }

        [Fact]
        public async Task GetAll_ShouldReturnOkResultWithGroups()
        {
            var fakeGroups = new List<GroupDTO>
            {
                new GroupDTO { Id = 1, Name = "БСТД-F2-24-1-ПІ" },
                new GroupDTO { Id = 2, Name = "ПІ-2" }
            };
            
            _mockGroupService.Setup(s => s.GetAllGroupsAsync()).ReturnsAsync(fakeGroups);

            var result = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedGroups = Assert.IsAssignableFrom<IEnumerable<GroupDTO>>(okResult.Value);
            
            Assert.Equal(2, returnedGroups.Count());
            Assert.Equal("БСТД-F2-24-1-ПІ", returnedGroups.First().Name);
        }

        [Fact]
        public async Task Add_ShouldReturnOkResult_WhenValidDto()
        {
            var newGroup = new GroupDTO { Name = "Нова Група" };

            var result = await _controller.Add(newGroup);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Групу успішно додано.", okResult.Value);
            
            _mockGroupService.Verify(s => s.AddGroupAsync(newGroup), Times.Once);
        }

        [Fact]
        public async Task Delete_ShouldReturnOkResult_WhenDeletionIsSuccessful()
        {
            int groupId = 1;
            _mockGroupService.Setup(s => s.DeleteGroupAsync(groupId)).Returns(Task.CompletedTask);

            var result = await _controller.Delete(groupId);

            Assert.IsType<OkObjectResult>(result);
            _mockGroupService.Verify(s => s.DeleteGroupAsync(groupId), Times.Once);
        }

        [Fact]
        public async Task Delete_ShouldReturnBadRequest_WhenExceptionIsThrown()
        {
            int groupId = 1;
            string errorMessage = "База даних недоступна";
            
            _mockGroupService.Setup(s => s.DeleteGroupAsync(groupId)).ThrowsAsync(new Exception(errorMessage));

            var result = await _controller.Delete(groupId);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal($"Не вдалося видалити: {errorMessage}", badRequestResult.Value);
        }
    }
}