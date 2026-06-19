using SchoolApp.DTO;
using SchoolApp.Utilites.Enums;
using SchoolApp.View.Dialogs;
using System;
using System.Threading.Tasks;

namespace SchoolApp.Service.CRUDCommand
{
    public class TutorCRUDCommandService : ICRUDCommandService
    {
        private ITutorService _sutorService;
        private ViewEnum _viewEnum;

        public TutorCRUDCommandService(ITutorService sutorService, ViewEnum viewEnum)
        {
            _sutorService = sutorService;
            _viewEnum = viewEnum;
        }

        public async Task AddItemAsync(object sutorDTO)
        {
            if (sutorDTO == null)
            {
                throw new ArgumentNullException(nameof(sutorDTO));
            }

            try
            {
                TutorItemDialog TutorItemDialog = new TutorItemDialog(sutorDTO as TutorDTO, ItemDialogCRUDEnum.Add, _viewEnum);

                if (TutorItemDialog.ShowDialog() == true)
                {
                    await _sutorService.CreateTutorAsync(TutorItemDialog.Tutor);
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task EditItemAsync(object sutorDTO)
        {
            if (sutorDTO == null)
            {
                throw new ArgumentNullException(nameof(sutorDTO));
            }

            try
            {
                TutorItemDialog editTutor = new TutorItemDialog(sutorDTO as TutorDTO, ItemDialogCRUDEnum.Edit, _viewEnum);

                if (editTutor.ShowDialog() == true)
                {
                    await _sutorService.UpdateTutorAsync(editTutor.Tutor);
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task DeleteItemAsync(object sutorDTO)
        {
            if (sutorDTO == null)
            {
                throw new ArgumentNullException(nameof(sutorDTO));
            }

            try
            {
                TutorItemDialog deleteTutor = new TutorItemDialog(sutorDTO as TutorDTO, ItemDialogCRUDEnum.Delete, _viewEnum);

                if (deleteTutor.ShowDialog() == true)
                {
                    await _sutorService.DeleteTutorAsync(deleteTutor.Tutor.TutorId);
                }
            }
            catch
            {
                throw;
            }
        }
    }
}
