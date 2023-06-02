using Raven.Migrations;

namespace Engi.Substrate.Server.Migrations;

[Migration(7)]
public class _007_AddFailedField : Migration
{
    public override void Up()
    {
        PatchCollection(@"
            from JobAttemptedSnapshots
            update {
                this.Completed = true
                this.Failed = false
            }
        ");
    }
}
