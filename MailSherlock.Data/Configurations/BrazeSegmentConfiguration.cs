namespace MailSherlock.Data.Configurations;

public class BrazeSegmentConfiguration : IEntityTypeConfiguration<BrazeSegment>
{
    public void Configure(EntityTypeBuilder<BrazeSegment> builder)
    {
        builder.ToTable("BrazeSegments");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd().UseIdentityByDefaultColumn();

        builder.Property(x => x.SegmentId).IsRequired().HasMaxLength(100);
        builder.HasIndex(x => x.SegmentId).IsUnique();

        builder.Property(x => x.Name).IsRequired().HasMaxLength(250);

        builder.Property(x => x.LastSyncedAt).IsRequired();
    }
}