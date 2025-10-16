using FluentMigrator;

namespace LoveClock.Infrastructure.Migrations.Versions
{
    [Migration(DatabaseVersions.TABLE_DEDICATION, "Create table to save the dedication information.")]
    public class Version0000002 : VersionBase
    {
        public override void Up()
        {
            CreateTable("Dedication")
                .WithColumn("Name").AsString().NotNullable()
                .WithColumn("DedicatedName").AsString().NotNullable()
                .WithColumn("LoveText").AsString().NotNullable()
                .WithColumn("DatingTime").AsDateTime().NotNullable()
                .WithColumn("VideoLink").AsString().NotNullable()
                .WithColumn("UserId").AsInt64().NotNullable().ForeignKey("FK_Dedication_User_Id", "Users", "Id");
        }
    }
}
