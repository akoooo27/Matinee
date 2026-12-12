using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Identity.Api.Database.Migrations.IdentityServer;

/// <inheritdoc />
public partial class _20261211233212_InitialOperationalStoreSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "IdentityServer");

        migrationBuilder.CreateTable(
            name: "DeviceCodes",
            schema: "IdentityServer",
            columns: table => new
            {
                UserCode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                DeviceCode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                SubjectId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                SessionId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                ClientId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                Expiration = table.Column<DateTime>(type: "datetime2", nullable: false),
                Data = table.Column<string>(type: "nvarchar(max)", maxLength: 50000, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DeviceCodes", x => x.UserCode);
            });

        migrationBuilder.CreateTable(
            name: "Keys",
            schema: "IdentityServer",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Version = table.Column<int>(type: "int", nullable: false),
                Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                Use = table.Column<string>(type: "nvarchar(450)", nullable: true),
                Algorithm = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                IsX509Certificate = table.Column<bool>(type: "bit", nullable: false),
                DataProtected = table.Column<bool>(type: "bit", nullable: false),
                Data = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Keys", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PersistedGrants",
            schema: "IdentityServer",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Key = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                SubjectId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                SessionId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                ClientId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                Expiration = table.Column<DateTime>(type: "datetime2", nullable: true),
                ConsumedTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                Data = table.Column<string>(type: "nvarchar(max)", maxLength: 50000, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PersistedGrants", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PushedAuthorizationRequests",
            schema: "IdentityServer",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ReferenceValueHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                Parameters = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PushedAuthorizationRequests", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SamlLogoutSessions",
            schema: "IdentityServer",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                LogoutId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                SerializedSession = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                Version = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SamlLogoutSessions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SamlSigninStates",
            schema: "IdentityServer",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SerializedState = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                ServiceProviderEntityId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SamlSigninStates", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ServerSideSessions",
            schema: "IdentityServer",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Scheme = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                SubjectId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                SessionId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                Renewed = table.Column<DateTime>(type: "datetime2", nullable: false),
                Expires = table.Column<DateTime>(type: "datetime2", nullable: true),
                Data = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Version = table.Column<int>(type: "int", nullable: false, defaultValue: 1)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServerSideSessions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SamlLogoutSessionRequestIndices",
            schema: "IdentityServer",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RequestId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                SamlLogoutSessionId = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SamlLogoutSessionRequestIndices", x => x.Id);
                table.ForeignKey(
                    name: "FK_SamlLogoutSessionRequestIndices_SamlLogoutSessions_SamlLogoutSessionId",
                    column: x => x.SamlLogoutSessionId,
                    principalSchema: "IdentityServer",
                    principalTable: "SamlLogoutSessions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_DeviceCodes_DeviceCode",
            schema: "IdentityServer",
            table: "DeviceCodes",
            column: "DeviceCode",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_DeviceCodes_Expiration",
            schema: "IdentityServer",
            table: "DeviceCodes",
            column: "Expiration");

        migrationBuilder.CreateIndex(
            name: "IX_Keys_Use",
            schema: "IdentityServer",
            table: "Keys",
            column: "Use");

        migrationBuilder.CreateIndex(
            name: "IX_PersistedGrants_ConsumedTime",
            schema: "IdentityServer",
            table: "PersistedGrants",
            column: "ConsumedTime");

        migrationBuilder.CreateIndex(
            name: "IX_PersistedGrants_Expiration",
            schema: "IdentityServer",
            table: "PersistedGrants",
            column: "Expiration");

        migrationBuilder.CreateIndex(
            name: "IX_PersistedGrants_Key",
            schema: "IdentityServer",
            table: "PersistedGrants",
            column: "Key",
            unique: true,
            filter: "[Key] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_PersistedGrants_SubjectId_ClientId_Type",
            schema: "IdentityServer",
            table: "PersistedGrants",
            columns: new[] { "SubjectId", "ClientId", "Type" });

        migrationBuilder.CreateIndex(
            name: "IX_PersistedGrants_SubjectId_SessionId_Type",
            schema: "IdentityServer",
            table: "PersistedGrants",
            columns: new[] { "SubjectId", "SessionId", "Type" });

        migrationBuilder.CreateIndex(
            name: "IX_PushedAuthorizationRequests_ExpiresAtUtc",
            schema: "IdentityServer",
            table: "PushedAuthorizationRequests",
            column: "ExpiresAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_PushedAuthorizationRequests_ReferenceValueHash",
            schema: "IdentityServer",
            table: "PushedAuthorizationRequests",
            column: "ReferenceValueHash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SamlLogoutSessionRequestIndices_RequestId",
            schema: "IdentityServer",
            table: "SamlLogoutSessionRequestIndices",
            column: "RequestId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SamlLogoutSessionRequestIndices_SamlLogoutSessionId",
            schema: "IdentityServer",
            table: "SamlLogoutSessionRequestIndices",
            column: "SamlLogoutSessionId");

        migrationBuilder.CreateIndex(
            name: "IX_SamlLogoutSessions_ExpiresAtUtc",
            schema: "IdentityServer",
            table: "SamlLogoutSessions",
            column: "ExpiresAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_SamlLogoutSessions_LogoutId",
            schema: "IdentityServer",
            table: "SamlLogoutSessions",
            column: "LogoutId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SamlSigninStates_ExpiresAtUtc",
            schema: "IdentityServer",
            table: "SamlSigninStates",
            column: "ExpiresAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_SamlSigninStates_StateId",
            schema: "IdentityServer",
            table: "SamlSigninStates",
            column: "StateId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ServerSideSessions_DisplayName",
            schema: "IdentityServer",
            table: "ServerSideSessions",
            column: "DisplayName");

        migrationBuilder.CreateIndex(
            name: "IX_ServerSideSessions_Expires",
            schema: "IdentityServer",
            table: "ServerSideSessions",
            column: "Expires");

        migrationBuilder.CreateIndex(
            name: "IX_ServerSideSessions_Key",
            schema: "IdentityServer",
            table: "ServerSideSessions",
            column: "Key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ServerSideSessions_SessionId",
            schema: "IdentityServer",
            table: "ServerSideSessions",
            column: "SessionId");

        migrationBuilder.CreateIndex(
            name: "IX_ServerSideSessions_SubjectId",
            schema: "IdentityServer",
            table: "ServerSideSessions",
            column: "SubjectId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "DeviceCodes",
            schema: "IdentityServer");

        migrationBuilder.DropTable(
            name: "Keys",
            schema: "IdentityServer");

        migrationBuilder.DropTable(
            name: "PersistedGrants",
            schema: "IdentityServer");

        migrationBuilder.DropTable(
            name: "PushedAuthorizationRequests",
            schema: "IdentityServer");

        migrationBuilder.DropTable(
            name: "SamlLogoutSessionRequestIndices",
            schema: "IdentityServer");

        migrationBuilder.DropTable(
            name: "SamlSigninStates",
            schema: "IdentityServer");

        migrationBuilder.DropTable(
            name: "ServerSideSessions",
            schema: "IdentityServer");

        migrationBuilder.DropTable(
            name: "SamlLogoutSessions",
            schema: "IdentityServer");
    }
}
