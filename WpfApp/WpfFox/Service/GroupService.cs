using SchoolApp.DTO;
using SchoolModel.Entities;
using SchoolModel.Repositories;
using SchoolModel.UnitOfWork;
using SchoolModel.ValueObjects;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SchoolApp.Service
{
    public class GroupService : IGroupService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGroupRepository<Group> _groupRepository;

        public GroupService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _groupRepository = unitOfWork.Groups;
        }

        public async Task<IEnumerable<GroupDTO>> GetAllGroupsAsync()
        {
            var groups = await _groupRepository.GetAllGroupsWithProjectionAsync(GroupDTO.GroupSelector);

            return groups;
        }

        public async Task<IEnumerable<GroupDTO>> GetGroupsOfCourseAsync(int? courseId)
        {
            if (courseId is null)
            {
                throw new ArgumentNullException(nameof(courseId));
            }

            var groups = await _groupRepository.GetGroupsOfCourseWithProjectionAsync(courseId, GroupDTO.GroupSelector);

            return groups;
        }

        public async Task<GroupDTO> GetGroupWithMasterAsync(int? groupId)
        {
            if (groupId is null)
            {
                throw new ArgumentNullException(nameof(groupId));
            }

            var groupDTO = await _groupRepository.GetWithMasterProjectionAsync(groupId, GroupDTO.GroupWithMasterSelector);

            return groupDTO;
        }

        public async Task CreateGroupAsync(GroupDTO groupDTO)
        {
            if (groupDTO is null)
            {
                throw new ArgumentNullException(nameof(groupDTO));
            }

            var group = new Group(groupDTO.CourseId, new Name(groupDTO.Name));

            try
            {
                await _groupRepository.CreateAsync(group);
                await _unitOfWork.Save();
            }
            catch
            {
                _groupRepository.Delete(group);
                throw;
            }
        }

        public async Task UpdateGroupAsync(GroupDTO groupDTO)
        {
            if (groupDTO is null)
            {
                throw new ArgumentNullException(nameof(groupDTO));
            }

            var group = await _groupRepository.GetAsync(groupDTO.GroupId);
            group.Change(groupDTO.CourseId, new Name(groupDTO.Name));

            _groupRepository.Update(group);
            await _unitOfWork.Save();
        }

        public async Task DeleteGroupAsync(int? groupId)
        {
            if (groupId is null)
            {
                throw new ArgumentNullException(nameof(groupId));
            }

            var group = await _groupRepository.GetWithDetailAsync(groupId);
            _groupRepository.Delete(group);
            await _unitOfWork.Save();
        }

    }
}
