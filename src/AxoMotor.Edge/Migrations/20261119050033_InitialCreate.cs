using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace AxoMotor.Edge.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Devices",
                columns: table => new
                {
                    DeviceId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    SerialNumber = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false),
                    Tag = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: false),
                    Type = table.Column<string>(type: "enum('Hub', 'Camera', 'Sensor')", nullable: false),
                    BatteryLevel = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    IsEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    RegisteredAt = table.Column<DateTimeOffset>(type: "timestamp", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp", nullable: true, defaultValueSql: "NULL ON UPDATE CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.DeviceId);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Trips",
                columns: table => new
                {
                    TripUId = table.Column<Guid>(type: "char(36)", nullable: false),
                    DriverUId = table.Column<Guid>(type: "char(36)", nullable: false),
                    Status = table.Column<string>(type: "enum('Planned', 'Delayed', 'OnRoute', 'AtBase', 'Stopped', 'Finished', 'Cancelled', 'Aborted', 'GpsSignalLost')", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    StartedAt = table.Column<DateTimeOffset>(type: "timestamp", nullable: true),
                    FinishedAt = table.Column<DateTimeOffset>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.TripUId);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SensorTelemetries",
                columns: table => new
                {
                    RecordId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    DeviceId = table.Column<long>(type: "bigint", nullable: false),
                    AccelX = table.Column<decimal>(type: "decimal(10,5)", nullable: false),
                    AccelY = table.Column<decimal>(type: "decimal(10,5)", nullable: false),
                    AccelZ = table.Column<decimal>(type: "decimal(10,5)", nullable: false),
                    AccelTotal = table.Column<decimal>(type: "decimal(10,5)", nullable: false),
                    AccelLong = table.Column<decimal>(type: "decimal(10,5)", nullable: false),
                    AccelLat = table.Column<decimal>(type: "decimal(10,5)", nullable: false),
                    YawRate = table.Column<decimal>(type: "decimal(10,5)", nullable: false),
                    Jerk = table.Column<decimal>(type: "decimal(10,5)", nullable: false),
                    RegisteredAt = table.Column<DateTimeOffset>(type: "timestamp", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.RecordId);
                    table.ForeignKey(
                        name: "FK_SensorTelemetries_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "DeviceId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Positions",
                columns: table => new
                {
                    PositionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    TripUId = table.Column<Guid>(type: "char(36)", nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(10,6)", nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(10,6)", nullable: false),
                    Speed = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    WasCopied = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    RegisteredAt = table.Column<DateTimeOffset>(type: "timestamp", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.PositionId);
                    table.ForeignKey(
                        name: "FK_Positions_Trips_TripUId",
                        column: x => x.TripUId,
                        principalTable: "Trips",
                        principalColumn: "TripUId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "VideoRecordings",
                columns: table => new
                {
                    RecordingId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    DeviceId = table.Column<long>(type: "bigint", nullable: false),
                    TripUId = table.Column<Guid>(type: "char(36)", nullable: true),
                    FileUrl = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false),
                    Quality = table.Column<string>(type: "enum('SD', 'HD', 'UHD')", nullable: false),
                    TotalDuration = table.Column<TimeSpan>(type: "time", nullable: false),
                    CapturedAt = table.Column<DateTimeOffset>(type: "timestamp", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.RecordingId);
                    table.ForeignKey(
                        name: "FK_VideoRecordings_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "DeviceId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VideoRecordings_Trips_TripUId",
                        column: x => x.TripUId,
                        principalTable: "Trips",
                        principalColumn: "TripUId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "DeviceEvents",
                columns: table => new
                {
                    EventId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    DeviceId = table.Column<long>(type: "bigint", nullable: false),
                    TripUId = table.Column<Guid>(type: "char(36)", nullable: true),
                    PositionId = table.Column<long>(type: "bigint", nullable: true),
                    Code = table.Column<string>(type: "enum('DeviceReset', 'DeviceDisconnected', 'VideoRecordingStopped', 'VideoRecordingStarted', 'CameraFailure', 'BatteryLevelUpdated', 'CriticalBatteryLevel', 'StorageFull', 'StorageFailure', 'ImpactDetected', 'MinorShockDetected', 'HarshAcceleration', 'HarshBraking', 'HarshCornering', 'GpsSignalLost', 'GpsSignalRestored', 'MobileDataLost', 'MobileDataRestored', 'TamperingDetected', 'AdminAccessRegistered', 'DriverAccessRegistered')", nullable: false),
                    AdditionalData = table.Column<string>(type: "longtext", nullable: true),
                    WasCopied = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    RegisteredAt = table.Column<DateTimeOffset>(type: "timestamp", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.EventId);
                    table.ForeignKey(
                        name: "FK_DeviceEvents_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "DeviceId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DeviceEvents_Positions_PositionId",
                        column: x => x.PositionId,
                        principalTable: "Positions",
                        principalColumn: "PositionId");
                    table.ForeignKey(
                        name: "FK_DeviceEvents_Trips_TripUId",
                        column: x => x.TripUId,
                        principalTable: "Trips",
                        principalColumn: "TripUId",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceEvents_DeviceId",
                table: "DeviceEvents",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceEvents_PositionId",
                table: "DeviceEvents",
                column: "PositionId");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceEvents_TripUId",
                table: "DeviceEvents",
                column: "TripUId");

            migrationBuilder.CreateIndex(
                name: "IX_Devices_DeviceId",
                table: "Devices",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_Devices_SerialNumber",
                table: "Devices",
                column: "SerialNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Positions_TripUId",
                table: "Positions",
                column: "TripUId");

            migrationBuilder.CreateIndex(
                name: "IX_SensorTelemetries_DeviceId",
                table: "SensorTelemetries",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_Trips_DriverUId",
                table: "Trips",
                column: "DriverUId");

            migrationBuilder.CreateIndex(
                name: "IX_VideoRecordings_DeviceId",
                table: "VideoRecordings",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_VideoRecordings_TripUId",
                table: "VideoRecordings",
                column: "TripUId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DeviceEvents");

            migrationBuilder.DropTable(
                name: "SensorTelemetries");

            migrationBuilder.DropTable(
                name: "VideoRecordings");

            migrationBuilder.DropTable(
                name: "Positions");

            migrationBuilder.DropTable(
                name: "Devices");

            migrationBuilder.DropTable(
                name: "Trips");
        }
    }
}
