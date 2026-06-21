using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using BLL.DTOs;
using BLL.Services;
using DAL.Entities;
using DAL.Interfaces;
using Moq;
using Xunit;

namespace Tests.Services
{
    public class GroupServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IRepository<Group>> _mockGroupRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly GroupService _groupService;

        public GroupServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockGroupRepository = new Mock<IRepository<Group>>();
            _mockMapper = new Mock<IMapper>();

            _mockUnitOfWork.Setup(uow => uow.GroupRepository).Returns(_mockGroupRepository.Object);

            _groupService = new GroupService(_mockUnitOfWork.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetAllGroupsAsync_ShouldReturnListOfGroupDTOs()
        {
            // Arrange
            var fakeGroups = new List<Group>
            {
                new Group { Id = 1, Name = "ПІ-1" },
                new Group { Id = 2, Name = "ПІ-2" }
            };

            var fakeGroupDTOs = new List<GroupDTO>
            {
                new GroupDTO { Id = 1, Name = "ПІ-1" },
                new GroupDTO { Id = 2, Name = "ПІ-2" }
            };

            _mockGroupRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(fakeGroups);

            _mockMapper.Setup(m => m.Map<IEnumerable<GroupDTO>>(fakeGroups))
                       .Returns(fakeGroupDTOs);

            var result = await _groupService.GetAllGroupsAsync();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.Equal("ПІ-1", result.First().Name);
            
            _mockGroupRepository.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task AddGroupAsync_ShouldCallRepositoryAddAndSaveChanges()
        {
            var newGroupDTO = new GroupDTO { Name = "Нова Група" };
            var newGroup = new Group { Name = "Нова Група" };

            _mockMapper.Setup(m => m.Map<Group>(newGroupDTO)).Returns(newGroup);

            await _groupService.AddGroupAsync(newGroupDTO);

            _mockGroupRepository.Verify(r => r.AddAsync(newGroup), Times.Once);
            _mockUnitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteGroupAsync_ShouldCallSaveChanges()
        {
            int groupId = 1;
            var fakeGroup = new Group { Id = groupId, Name = "Точно існуюча група" };
            var fakeGroups = new List<Group> { fakeGroup };

            _mockGroupRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(fakeGroups);

            await _groupService.DeleteGroupAsync(groupId);

            _mockGroupRepository.Verify(r => r.Delete(fakeGroup), Times.Once);
            
            _mockUnitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }
    }
}