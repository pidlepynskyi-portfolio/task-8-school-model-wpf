using SchoolModel.ValueObjects;

namespace SchoolModel.Entities
{
    public class Student : Entity
    {
        public int? GroupId { get; private set; }

        public PersonName StudentName { get; private set; }

        public Group? Group { get; private set; }

        protected Student() { }
        public Student(int? groupId, PersonName studentName) : this()
        {
            ValidateArguments(groupId, studentName);

            GroupId = groupId;
            StudentName = studentName;
        }

        public void Change(int? groupId, PersonName studentName)
        {
            ValidateArguments(groupId, studentName);

            GroupId = groupId;
            StudentName = studentName;
        }

        private void ValidateArguments(int? groupId, PersonName studentName)
        {
            if (groupId is null)
            {
                throw new ArgumentNullException(nameof(groupId));
            }

            if (groupId <= 0)
            {
                throw new ArgumentException("GroupId could be is bigger then ziro!");
            }

            if (studentName is null)
            {
                throw new ArgumentNullException(nameof(studentName));
            }
        }
    }
}
