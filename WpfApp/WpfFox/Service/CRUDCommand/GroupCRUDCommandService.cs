using SchoolApp.DTO;
using SchoolApp.Utilites.Enums;
using SchoolApp.View.Dialogs;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace SchoolApp.Service.CRUDCommand
{
    public class GroupCRUDCommandService : ICRUDCommandService
    {
        private IGroupService _groupService;
        private ViewEnum _viewEnum;
        public GroupCRUDCommandService(IGroupService groupService, ViewEnum viewEnum)
        {
            _groupService = groupService;
            _viewEnum = viewEnum;
        }

        public async Task AddItemAsync(object groupDTO)
        {
            if (groupDTO == null)
            {
                throw new ArgumentNullException(nameof(groupDTO));
            }

            try
            {
                GroupItemDialog GroupItemDialog = new GroupItemDialog(groupDTO as GroupDTO, ItemDialogCRUDEnum.Add, _viewEnum);

                if (GroupItemDialog.ShowDialog() == true)
                {
                    await _groupService.CreateGroupAsync(GroupItemDialog.Group);
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task EditItemAsync(object groupDTO)
        {
            if (groupDTO == null)
            {
                throw new ArgumentNullException(nameof(groupDTO));
            }

            try
            {
                GroupItemDialog editGroup = new GroupItemDialog(groupDTO as GroupDTO, ItemDialogCRUDEnum.Edit);

                if (editGroup.ShowDialog() == true)
                {
                    await _groupService.UpdateGroupAsync(editGroup.Group);
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task DeleteItemAsync(object groupDTO)
        {
            if (groupDTO == null)
            {
                throw new ArgumentNullException(nameof(groupDTO));
            }

            try
            {
                GroupItemDialog deleteGroup = new GroupItemDialog(groupDTO as GroupDTO, ItemDialogCRUDEnum.Delete);

                if (deleteGroup.ShowDialog() == true)
                {
                    await _groupService.DeleteGroupAsync(deleteGroup.Group.GroupId);
                }
            }
            catch
            {
                throw;
            }
        }
    }
}
