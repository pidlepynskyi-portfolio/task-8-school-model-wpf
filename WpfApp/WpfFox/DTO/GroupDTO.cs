using SchoolApp.Utilites;
using SchoolModel.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace SchoolApp.DTO
{
    public class GroupDTO : ViewModelBase
    {
        private int _groupId;
        public int GroupId
        {
            get { return _groupId; }
            set
            {
                _groupId = value;
                OnPropertyChanged(nameof(GroupId));
            }
        }

        private string? _name;
        public string? Name
        {
            get { return _name; }
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        private int? _courseId;
        public int? CourseId
        {
            get { return _courseId; }
            set
            {
                _courseId = value;
                OnPropertyChanged(nameof(CourseId));
            }
        }

        public CourseDTO courseDTO { get; set; }

        public List<HeaderForTreeItemGroup> HeadersForTreeItemGroup => new List<HeaderForTreeItemGroup>()
        {
            new HeaderForTreeItemGroup()
            {
                GroupId = GroupId,
                Header = "Students",
                Nodes = new List<object>() { new StudentDTO() }
            },
            new HeaderForTreeItemGroup()
            {
                GroupId = GroupId,
                Header = "Tutors",
                Nodes = new List<object>() { new TutorDTO() }
            }
        };

        public List<StudentDTO> StudentsDTO { get; set; } = new List<StudentDTO>()
        {
            new StudentDTO()
        };

        public List<TutorDTO> TutorsDTO { get; set; } = new List<TutorDTO>()
        {
            new TutorDTO()
        };

        public static Expression<Func<Group, GroupDTO>> GroupSelector
        {
            get
            {
                return group => new GroupDTO()
                {
                    GroupId = group.Id,
                    CourseId = group.CourseId,
                    Name = group.Name.Value
                };
            }
        }

        public static Expression<Func<Group, GroupDTO>> GroupNameSelector
        {
            get
            {
                return group => new GroupDTO()
                {
                    GroupId = group.Id,
                    Name = group.Name.Value
                };
            }
        }


        public static Expression<Func<Group, GroupDTO>> GroupWithMasterSelector
        {
            get
            {
                return group => new GroupDTO()
                {
                    GroupId = group.Id,
                    CourseId = group.CourseId,
                    Name = group.Name.Value,

                    courseDTO = new CourseDTO()
                    {
                        Name = group.Course.DataCourse.Name
                    }
                };
            }
        }

        public override string ToString()
        {
            return $"{Name}";
        }
    }
}
