using FluentMigrator;

namespace LoveClock.Infrastructure.Migrations.Versions
{
    [Migration(DatabaseVersions.IMAGES_FOR_DEDICATION, "Add collumn on dedication table to save images.")]
    public class Version0000003 : VersionBase
    {
        public override void Up()
        {
            Alter.Table("Dedication").AddColumn("ImageIdentifier").AsString().Nullable();
        }
    }
}
