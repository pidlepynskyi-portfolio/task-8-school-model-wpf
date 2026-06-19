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
    public class TutorService : ITutorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITutorRepository<Tutor> _tutorRepository;
        //private readonly IGroupRepository<Group> _groupRepository;

        public TutorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));

            _tutorRepository = unitOfWork.Tutors;
            //_groupRepository = unitOfWork.Groups;
        }

        public async Task<List<TutorDTO>> GetTutorsOfGroupAsync(int? groupId)
        {
            if (groupId is null)
            {
                throw new ArgumentNullException(nameof(groupId));
            }

            var tutors = await _tutorRepository.GetTutorsOfGroupWithProjectionAsync(groupId, TutorDTO.TutorSelector);

            return tutors;
        }

        public async Task CreateTutorAsync(TutorDTO tutorDTO)
        {
            if (tutorDTO is null)
            {
                throw new ArgumentNullException(nameof(tutorDTO));
            }

            var tutor = new Tutor(tutorDTO.GroupId, new PersonName(new Name(tutorDTO.FirstName), new Name(tutorDTO.LastName)));

            await _tutorRepository.CreateAsync(tutor);
            await _unitOfWork.Save();
        }

        public async Task UpdateTutorAsync(TutorDTO tutorDTO)
        {
            if (tutorDTO is null)
            {
                throw new ArgumentNullException(nameof(tutorDTO));
            }

            var tutor = await _tutorRepository.GetAsync(tutorDTO.TutorId);
            tutor.Change(tutorDTO.GroupId, new PersonName(new Name(tutorDTO.FirstName), new Name(tutorDTO.LastName)));

            _tutorRepository.Update(tutor);
            await _unitOfWork.Save();
        }

        public async Task DeleteTutorAsync(int? tutorId)
        {
            if (tutorId is null)
            {
                throw new ArgumentNullException(nameof(tutorId));
            }

            var tutor = await _tutorRepository.GetAsync(tutorId);

            _tutorRepository.Delete(tutor);
            await _unitOfWork.Save();
        }
    }
}
