using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolModel.Entities;

namespace SchoolModel.DataSourse
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("COURSES");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Id)
                .HasColumnName("COURSE_ID")
                .ValueGeneratedOnAdd();            
            
            builder.OwnsOne(
                b => b.DataCourse,
                dc =>
                {
                    dc.Property(p => p.Name)
                        .HasColumnName("NAME")
                        .HasColumnType("nvarchar(100)")
                        .IsRequired();
                    dc.HasIndex(p => p.Name).IsUnique(true);

                    dc.Property(p => p.Description)
                        .HasColumnName("DESCRIPTION")
                        .HasColumnType("nvarchar(max)");
                });
        }
    }
}
