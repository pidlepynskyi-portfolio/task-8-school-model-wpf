using SchoolModel.DataSourse;
using SchoolModel.Entities;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace SchoolModel.Repositories
{
    public class GroupRepository : IGroupRepository<Group>
    {
        private readonly SchoolContext _dbContext;

        public GroupRepository(SchoolContext schoolContext)
        {
            _dbContext = schoolContext;
        }

        public async Task<IEnumerable<TResult>> GetAllGroupsWithProjectionAsync<TResult>(Expression<Func<Group, TResult>> selector)
        {
            if (selector is null)
            {
                throw new ArgumentNullException(nameof(selector));
            }

            var result = await _dbContext.Groups
                .Select(selector)
                .ToListAsync();

            return result;
        }

        public async Task<IEnumerable<TResult>> GetGroupsOfCourseWithProjectionAsync<TResult>(int? courseId, Expression<Func<Group, TResult>> selector)
        {
            if (courseId == null)
            {
                throw new ArgumentNullException(nameof(courseId));
            }

            if (selector is null)
            {
                throw new ArgumentNullException(nameof(selector));
            }

            var result = await _dbContext.Groups
                .Where(g => g.CourseId == courseId)
                .Select(selector)
                .ToListAsync();

            return result;
        }

        public async Task<Group> GetAsync(int? groupId)
        {
            if (groupId == null)
            {
                throw new ArgumentNullException(nameof(groupId));
            }

            var group = await _dbContext.Groups
                .Where(g => g.Id == groupId)
                .SingleOrDefaultAsync();

            return group;
        }

        public async Task<Group> GetWithDetailAsync(int? groupId)
        {
            if (groupId == null)
            {
                throw new ArgumentNullException(nameof(groupId));
            }

            var group = await _dbContext.Groups
                .Include(p => p.Students)
                .Where(c => c.Id == groupId)
                .SingleOrDefaultAsync();

            return group;
        }

        public async Task<TResult> GetWithMasterProjectionAsync<TResult>(int? groupId, Expression<Func<Group, TResult>> selector)
        {
            if (groupId == null)
            {
                throw new ArgumentNullException(nameof(groupId));
            }

            var group = await _dbContext.Groups
                .Include(c => c.Course)
                .Where(g => g.Id == groupId)
                .Select(selector)
                .SingleOrDefaultAsync();

            return group;
        }

        public async Task CreateAsync(Group group)
        {
            if (group is null)
            {
                throw new ArgumentNullException(nameof(group));
            }

            await _dbContext.Groups.AddAsync(group);
        }

        public void Update(Group group)
        {
            if (group is null)
            {
                throw new ArgumentNullException(nameof(group));
            }

            _dbContext.Groups.Update(group);
        }

        public void Delete(Group group)
        {
            if (group is null)
            {
                throw new ArgumentNullException(nameof(group));
            }

            if (group.Students is null)
            {
                throw new NullReferenceException(nameof(group.Students));
            }

            if (group.Students.Count > 0)
            {
                throw new Exception("Deleting is not possible. \n\n" +
                    "Please clear the list of students in this group!");
            }

            _dbContext.Groups.Remove(group);
        }

    }
}
