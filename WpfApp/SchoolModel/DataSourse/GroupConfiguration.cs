using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolModel.Entities;

namespace SchoolModel.DataSourse
{
    public class GroupConfiguration : IEntityTypeConfiguration<Group>
    {
        public void Configure(EntityTypeBuilder<Group> builder)
        {
            builder.ToTable("GROUPS");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Id)
                .HasColumnName("GROUP_ID")
                .ValueGeneratedOnAdd();


            
            builder.OwnsOne(p => p.Name, n =>
            {
                n.Property(v => v.Value).HasColumnName("NAME");
                n.Property(v => v.Value).HasColumnType("nvarchar(30)");
                n.Property(v => v.Value).IsRequired();
                n.HasIndex(v => v.Value).IsUnique(true);
            });


            builder.Property(p => p.CourseId)
                .HasColumnName("COURSE_ID")
                .IsRequired();
            builder.HasOne(g => g.Course)
                .WithMany(c => c.Groups)
                .HasForeignKey(g => g.CourseId);
        }
    }
}
