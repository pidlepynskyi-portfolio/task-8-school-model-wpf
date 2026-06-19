using SchoolApp.Utilites;
using SchoolModel.Entities;
using System;
using System.Linq.Expressions;

namespace SchoolApp.DTO
{
    public class StudentDTO : ViewModelBase
    {
        private int _studentId;
        public int StudentId
        {
            get { return _studentId; }
            set
            {
                _studentId = value;
                OnPropertyChanged(nameof(StudentId));
            }
        }

        private int? _groupId;
        public int? GroupId
        {
            get { return _groupId; }
            set
            {
                _groupId = value;
                OnPropertyChanged(nameof(GroupId));
            }
        }

        private string _firstName;
        public string FirstName
        {
            get { return _firstName; }
            set
            {
                _firstName = value;
                OnPropertyChanged(nameof(FirstName));
            }
        }

        private string _lastName;
        public string LastName
        {
            get { return _lastName; }
            set
            {
                _lastName = value;
                OnPropertyChanged(nameof(LastName));
            }
        }

        public override string ToString()
        {
            return $"{FirstName} {LastName}";
        }

        public static Expression<Func<Student, StudentDTO>> StudentSelector
        {
            get
            {
                return student => new StudentDTO()
                {
                    StudentId = student.Id,
                    GroupId = student.GroupId,
                    FirstName = student.StudentName.FirstName.Value,
                    LastName = student.StudentName.LastName.Value
                };
            }
        }
    }
}
