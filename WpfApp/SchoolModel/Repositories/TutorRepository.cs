using SchoolModel.DataSourse;
using SchoolModel.Entities;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace SchoolModel.Repositories
{
    public class TutorRepository : ITutorRepository<Tutor>
    {
        private readonly SchoolContext _dbContext;

        public TutorRepository(SchoolContext schoolContext)
        {
            _dbContext = schoolContext;
        }

        public async Task<List<TResult>> GetTutorsOfGroupWithProjectionAsync<TResult>(int? groupId, Expression<Func<Tutor, TResult>> selector)
        {
            if (groupId is null)
            {
                throw new ArgumentNullException(nameof(groupId));
            }

            if (selector is null)
            {
                throw new ArgumentNullException(nameof(selector));
            }

            var result = await _dbContext.Tutors
                .Where(s => s.GroupId == groupId)
                .Select(selector)
                .ToListAsync();

            return result;
        }

        public async Task<Tutor> GetAsync(int? tutorId)
        {
            if (tutorId == null)
            {
                throw new ArgumentNullException(nameof(tutorId));
            }

            var tutor = await _dbContext.Tutors
                .Where(g => g.Id == tutorId)
                .SingleOrDefaultAsync();

            return tutor;
        }

        public async Task CreateAsync(Tutor tutor)
        {
            if (tutor is null)
            {
                throw new ArgumentNullException(nameof(tutor));
            }

            await _dbContext.Tutors.AddAsync(tutor);
        }

        public void Update(Tutor tutor)
        {
            if (tutor is null)
            {
                throw new ArgumentNullException(nameof(tutor));
            }

            _dbContext.Tutors.Update(tutor);
        }

        public void Delete(Tutor tutor)
        {
            if (tutor is null)
            {
                throw new ArgumentNullException(nameof(tutor));
            }

            _dbContext.Tutors.Remove(tutor);
        }

        public async Task DeleteAllTutorsOfGroupAsync(int? groupId)
        {
            if (groupId is null)
            {
                throw new ArgumentNullException(nameof(groupId));
            }

            await _dbContext.Tutors
                .Where(s => s.GroupId == groupId)
                .ExecuteDeleteAsync();
        }
    }
}
