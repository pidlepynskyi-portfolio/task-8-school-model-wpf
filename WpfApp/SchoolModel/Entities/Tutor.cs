using SchoolModel.ValueObjects;

namespace SchoolModel.Entities
{
    public class Tutor : Entity
    {
        public int? GroupId { get; private set; }

        public PersonName TutorName { get; private set; }

        public Group? Group { get; private set; }

        protected Tutor() { }
        public Tutor(int? groupId, PersonName studentName) : this()
        {
            ValidateArguments(groupId, studentName);

            GroupId = groupId;
            TutorName = studentName;
        }

        public void Change(int? groupId, PersonName tutorName)
        {
            ValidateArguments(groupId, tutorName);

            GroupId = groupId;
            TutorName = tutorName;
        }

        private void ValidateArguments(int? groupId, PersonName tutorName)
        {
            if (groupId is null)
            {
                throw new ArgumentNullException(nameof(groupId));
            }

            if (groupId <= 0)
            {
                throw new ArgumentException("GroupId could be is bigger then ziro!");
            }

            if (tutorName is null)
            {
                throw new ArgumentNullException(nameof(tutorName));
            }
        }
    }
}
