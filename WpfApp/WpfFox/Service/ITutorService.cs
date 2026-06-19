using SchoolApp.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SchoolApp.Service
{
    public interface ITutorService
    {
        Task<List<TutorDTO>> GetTutorsOfGroupAsync(int? groupId);
        Task CreateTutorAsync(TutorDTO tutorDTO);
        Task UpdateTutorAsync(TutorDTO tutorDTO);
        Task DeleteTutorAsync(int? id);
    }
}
