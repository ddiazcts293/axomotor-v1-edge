using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AxoMotor.Edge.Migrations
{
    /// <inheritdoc />
    public partial class UpdateEnumTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Quality",
                table: "VideoRecordings",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "enum('SD', 'HD', 'UHD')");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Trips",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "enum('Planned', 'Delayed', 'OnRoute', 'AtBase', 'Stopped', 'Finished', 'Cancelled', 'Aborted', 'GpsSignalLost')");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "Devices",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "enum('Hub', 'Camera', 'Sensor')");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "DeviceEvents",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "enum('DeviceReset', 'DeviceDisconnected', 'VideoRecordingStopped', 'VideoRecordingStarted', 'CameraFailure', 'BatteryLevelUpdated', 'CriticalBatteryLevel', 'StorageFull', 'StorageFailure', 'ImpactDetected', 'MinorShockDetected', 'HarshAcceleration', 'HarshBraking', 'HarshCornering', 'GpsSignalLost', 'GpsSignalRestored', 'MobileDataLost', 'MobileDataRestored', 'TamperingDetected', 'AdminAccessRegistered', 'DriverAccessRegistered')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Quality",
                table: "VideoRecordings",
                type: "enum('SD', 'HD', 'UHD')",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Trips",
                type: "enum('Planned', 'Delayed', 'OnRoute', 'AtBase', 'Stopped', 'Finished', 'Cancelled', 'Aborted', 'GpsSignalLost')",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "Devices",
                type: "enum('Hub', 'Camera', 'Sensor')",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "DeviceEvents",
                type: "enum('DeviceReset', 'DeviceDisconnected', 'VideoRecordingStopped', 'VideoRecordingStarted', 'CameraFailure', 'BatteryLevelUpdated', 'CriticalBatteryLevel', 'StorageFull', 'StorageFailure', 'ImpactDetected', 'MinorShockDetected', 'HarshAcceleration', 'HarshBraking', 'HarshCornering', 'GpsSignalLost', 'GpsSignalRestored', 'MobileDataLost', 'MobileDataRestored', 'TamperingDetected', 'AdminAccessRegistered', 'DriverAccessRegistered')",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");
        }
    }
}
