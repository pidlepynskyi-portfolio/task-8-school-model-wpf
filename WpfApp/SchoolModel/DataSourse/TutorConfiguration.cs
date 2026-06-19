using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolModel.Entities;

namespace SchoolModel.DataSourse
{
    public class TutorConfiguration : IEntityTypeConfiguration<Tutor>
    {
        public void Configure(EntityTypeBuilder<Tutor> builder)
        {
            builder.ToTable("TUTORS");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Id)
                .HasColumnName("TUTOR_ID")
                .ValueGeneratedOnAdd();

            builder.OwnsOne(b => b.TutorName, sn =>
            {
                sn.OwnsOne(p => p.FirstName, fn =>
                {
                    fn.Property(v => v.Value).HasColumnName("FIRST_NAME");
                    fn.Property(v => v.Value).HasColumnType("nvarchar(20)");
                    fn.Property(v => v.Value).IsRequired();
                });

                sn.OwnsOne(p => p.LastName, ln =>
                {
                    ln.Property(v => v.Value).HasColumnName("LAST_NAME");
                    ln.Property(v => v.Value).HasColumnType("nvarchar(30)");
                    ln.Property(v => v.Value).IsRequired();
                });
            });

            builder.Property(p => p.GroupId)
                .HasColumnName("GROUP_ID")
                .IsRequired();
            builder.HasOne(s => s.Group)
                .WithMany(g => g.Tutors)
                .HasForeignKey(s => s.GroupId);
        }

    }
}
