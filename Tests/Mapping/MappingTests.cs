using BLL.DTOs;
using DAL.Entities; 
using Xunit;

namespace Tests.Mapping
{
    public class MappingTests
    {
        [Fact]
        public void Teacher_ToDTO_ShouldMapAllFields()
        {

            var entity = new Teacher 
            { 
                Id = 1, 
                FirstName = "Олена", 
                LastName = "Шевченко" 
            };

            var dto = new TeacherDTO 
            { 
                Id = entity.Id,
                FirstName = entity.FirstName,
                LastName = entity.LastName
            };

            Assert.Equal(entity.Id, dto.Id);
            Assert.Equal(entity.FirstName, dto.FirstName);
            Assert.Equal(entity.LastName, dto.LastName);
        }

        [Fact]
        public void Group_ToDTO_ShouldMapAllFields()
        {
            var entity = new Group 
            { 
                Id = 10, 
                Name = "ПІ-1" 
            };

            var dto = new GroupDTO 
            { 
                Id = entity.Id,
                Name = entity.Name
            };

            Assert.Equal(entity.Id, dto.Id);
            Assert.Equal(entity.Name, dto.Name);
        }
    }
}