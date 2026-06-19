using SchoolApp.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SchoolApp.Service
{
    public interface IGroupService
    {
        Task<IEnumerable<GroupDTO>> GetAllGroupsAsync();
        Task<IEnumerable<GroupDTO>> GetGroupsOfCourseAsync(int? courseId);
        Task<GroupDTO> GetGroupWithMasterAsync(int? groupId);
        Task CreateGroupAsync(GroupDTO GroupDTO);
        Task UpdateGroupAsync(GroupDTO GroupDTO);
        Task DeleteGroupAsync(int? id);

    }
}
