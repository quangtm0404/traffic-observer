using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace to.core.Migrations
{
    /// <inheritdoc />
    public partial class _00initdb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:postgis", ",,");

            migrationBuilder.CreateTable(
                name: "Roads",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Source = table.Column<string>(type: "text", nullable: false),
                    Ref = table.Column<string>(type: "text", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: true),
                    RoadClass = table.Column<string>(type: "text", nullable: true),
                    SpeedLimitKph = table.Column<int>(type: "integer", nullable: true),
                    SpeedLimitSource = table.Column<string>(type: "text", nullable: true),
                    Geom = table.Column<MultiLineString>(type: "geometry(MultiLineString, 4326)", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roads", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TrafficSegments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RoadId = table.Column<Guid>(type: "uuid", nullable: false),
                    Geom = table.Column<LineString>(type: "geometry(LineString, 4326)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrafficSegments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrafficSegments_Roads_RoadId",
                        column: x => x.RoadId,
                        principalTable: "Roads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrafficObservations",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Provider = table.Column<string>(type: "text", nullable: false),
                    SegmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SpeedKph = table.Column<float>(type: "real", nullable: false),
                    FreeflowKph = table.Column<float>(type: "real", nullable: true),
                    Confidence = table.Column<float>(type: "real", nullable: true),
                    Raw = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrafficObservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrafficObservations_TrafficSegments_SegmentId",
                        column: x => x.SegmentId,
                        principalTable: "TrafficSegments",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TrafficObservations_SegmentId",
                table: "TrafficObservations",
                column: "SegmentId");

            migrationBuilder.CreateIndex(
                name: "IX_TrafficSegments_RoadId",
                table: "TrafficSegments",
                column: "RoadId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TrafficObservations");

            migrationBuilder.DropTable(
                name: "TrafficSegments");

            migrationBuilder.DropTable(
                name: "Roads");
        }
    }
}
