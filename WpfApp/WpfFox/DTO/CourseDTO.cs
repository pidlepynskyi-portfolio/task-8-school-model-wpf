using SchoolApp.Utilites;
using SchoolModel.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace SchoolApp.DTO
{
    public class CourseDTO : ViewModelBase
    {
        private int _courseId;
        public int CourseId
        {
            get { return _courseId; }
            set
            {
                _courseId = value;
                OnPropertyChanged(nameof(CourseId));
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

        private string? _description;
        public string? Description
        {
            get { return _description; }
            set
            {
                _description = value;
                OnPropertyChanged(nameof(Description));
            }
        }

        public List<GroupDTO> GroupsDTO { get; set; } = new List<GroupDTO>()
        {
            new GroupDTO()
        };

        public static Expression<Func<Course, CourseDTO>> CourseSelector
        {
            get
            {
                return course => new CourseDTO()
                {
                    CourseId = course.Id,
                    Name = course.DataCourse.Name,
                    Description = course.DataCourse.Description
                };
            }
        }

        public static Expression<Func<Course, CourseDTO>> CourseNameSelector
        {
            get
            {
                return course => new CourseDTO()
                {
                    CourseId = course.Id,
                    Name = course.DataCourse.Name
                };
            }
        }

        public override string ToString()
        {
            return $"{Name}";
        }
    }
}
