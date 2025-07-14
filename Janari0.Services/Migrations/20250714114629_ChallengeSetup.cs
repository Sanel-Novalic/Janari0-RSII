using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janari0.Services.Migrations
{
    /// <inheritdoc />
    public partial class ChallengeSetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Challenge14072025s",
                columns: table => new
                {
                    Challenge14072025Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NumberOfTasksNeeded = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Challenge14072025s", x => x.Challenge14072025Id);
                });
            
            migrationBuilder.InsertData(
                table: "Challenge14072025s",
                columns: new[] { "Challenge14072025Id", "Name", "NumberOfTasksNeeded", "Type" },
                values: new object[,]
                {
                    { 1, "Read 10 chapters of the book 1984", 10, 2 },
                    { 2, "Run 5 kilometres", 5, 0 },
                    { 3, "Write a 12 page blog", 12, 1},
                }
            );


            migrationBuilder.CreateTable(
                name: "ChallengeReward14072025s",
                columns: table => new
                {
                    ChallengeReward14072025Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChallengeId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RewardType = table.Column<int>(type: "int", nullable: false),
                    HoursToComplete = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChallengeReward14072025s", x => x.ChallengeReward14072025Id);
                    table.ForeignKey(
                        name: "FK_ChallengeReward14072025s_Challenge14072025s_ChallengeId",
                        column: x => x.ChallengeId,
                        principalTable: "Challenge14072025s",
                        principalColumn: "Challenge14072025Id",
                        onDelete: ReferentialAction.Cascade);
                });
            
            migrationBuilder.InsertData(
                table: "ChallengeReward14072025s",
                columns: new[] { "ChallengeReward14072025Id", "ChallengeId", "Name", "RewardType", "HoursToComplete" },
                values: new object[,]
                {
                    { 1, 1, "Win 50 challenge points", 0, 168 },
                    { 2, 2, "Win a runners badge", 1, 24 },
                    { 3, 3, "You win a special permit to edit our wiki!", 2, 168 },
                }
            );


            migrationBuilder.CreateTable(
                name: "PeerChallenge14072025s",
                columns: table => new
                {
                    PeerChallenge14072025Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChallengerId = table.Column<int>(type: "int", nullable: false),
                    ChallengedId = table.Column<int>(type: "int", nullable: false),
                    ChallengeId = table.Column<int>(type: "int", nullable: false),
                    InvitationStatus = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PeerChallenge14072025s", x => x.PeerChallenge14072025Id);
                    table.ForeignKey(
                        name: "FK_PeerChallenge14072025s_Challenge14072025s_ChallengeId",
                        column: x => x.ChallengeId,
                        principalTable: "Challenge14072025s",
                        principalColumn: "Challenge14072025Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PeerChallenge14072025s_Users_ChallengedId",
                        column: x => x.ChallengedId,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PeerChallenge14072025s_Users_ChallengerId",
                        column: x => x.ChallengerId,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.NoAction);
                });
            
            migrationBuilder.InsertData(
                table: "PeerChallenge14072025s",
                columns: new[] { "PeerChallenge14072025Id", "ChallengerId", "ChallengedId", "ChallengeId", "InvitationStatus", "CreatedAt" },
                values: new object[,]
                {
                    { 1, 1, 2, 1, 0, DateTime.Now },
                    { 2, 2, 1, 2, 1, DateTime.Now },
                    { 3, 2, 1, 3, 2, DateTime.Now },
                }
            );

            migrationBuilder.CreateTable(
                name: "UserChallenge14072025s",
                columns: table => new
                {
                    UserChallenge14072025Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    ChallengeId = table.Column<int>(type: "int", nullable: true),
                    AcceptanceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    NumberOfCompletedTasks = table.Column<int>(type: "int", nullable: false),
                    FinishedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserChallenge14072025s", x => x.UserChallenge14072025Id);
                    table.ForeignKey(
                        name: "FK_UserChallenge14072025s_Challenge14072025s_ChallengeId",
                        column: x => x.ChallengeId,
                        principalTable: "Challenge14072025s",
                        principalColumn: "Challenge14072025Id");
                    table.ForeignKey(
                        name: "FK_UserChallenge14072025s_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });
            
            migrationBuilder.InsertData(
                table: "UserChallenge14072025s",
                columns: new[] { "UserChallenge14072025Id", "UserId", "ChallengeId", "AcceptanceDate", "Status", "NumberOfCompletedTasks", "FinishedDate" },
                values: new object[,]
                {
                    { 1, 2, 1, DateTime.Now, 0, 0, DateTime.Now },
                    { 2, 1, 2, DateTime.Now, 0, 0 , DateTime.Now},
                    { 3, 1, 3, DateTime.Now, 0, 0 , DateTime.Now},
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Seller_ProductSaleID",
                table: "Seller",
                column: "ProductSaleID");

            migrationBuilder.CreateIndex(
                name: "IX_Seller_UserID",
                table: "Seller",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_OutputItems_ProductSaleID",
                table: "OutputItems",
                column: "ProductSaleID");

            migrationBuilder.CreateIndex(
                name: "IX_Output_BuyerID",
                table: "Output",
                column: "BuyerID");

            migrationBuilder.CreateIndex(
                name: "IX_Output_OrderID",
                table: "Output",
                column: "OrderID");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderID",
                table: "OrderItems",
                column: "OrderID");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductSaleID",
                table: "OrderItems",
                column: "ProductSaleID");

            migrationBuilder.CreateIndex(
                name: "IX_ChallengeReward14072025s_ChallengeId",
                table: "ChallengeReward14072025s",
                column: "ChallengeId");

            migrationBuilder.CreateIndex(
                name: "IX_PeerChallenge14072025s_ChallengedId",
                table: "PeerChallenge14072025s",
                column: "ChallengedId");

            migrationBuilder.CreateIndex(
                name: "IX_PeerChallenge14072025s_ChallengeId",
                table: "PeerChallenge14072025s",
                column: "ChallengeId");

            migrationBuilder.CreateIndex(
                name: "IX_PeerChallenge14072025s_ChallengerId",
                table: "PeerChallenge14072025s",
                column: "ChallengerId");

            migrationBuilder.CreateIndex(
                name: "IX_UserChallenge14072025s_ChallengeId",
                table: "UserChallenge14072025s",
                column: "ChallengeId");

            migrationBuilder.CreateIndex(
                name: "IX_UserChallenge14072025s_UserId",
                table: "UserChallenge14072025s",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Orders",
                table: "OrderItems",
                column: "OrderID",
                principalTable: "Orders",
                principalColumn: "OrderID");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_ProductsSale",
                table: "OrderItems",
                column: "ProductSaleID",
                principalTable: "ProductsSale",
                principalColumn: "ProductSaleID");

            migrationBuilder.AddForeignKey(
                name: "FK_Output_Buyer",
                table: "Output",
                column: "BuyerID",
                principalTable: "Buyer",
                principalColumn: "BuyerID");

            migrationBuilder.AddForeignKey(
                name: "FK_Output_Orders",
                table: "Output",
                column: "OrderID",
                principalTable: "Orders",
                principalColumn: "OrderID");

            migrationBuilder.AddForeignKey(
                name: "FK_OutputItems_ProductsSale",
                table: "OutputItems",
                column: "ProductSaleID",
                principalTable: "ProductsSale",
                principalColumn: "ProductSaleID");

            migrationBuilder.AddForeignKey(
                name: "FK_Seller_ProductsSale",
                table: "Seller",
                column: "ProductSaleID",
                principalTable: "ProductsSale",
                principalColumn: "ProductSaleID");

            migrationBuilder.AddForeignKey(
                name: "FK_Seller_Users",
                table: "Seller",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Orders",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_ProductsSale",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Output_Buyer",
                table: "Output");

            migrationBuilder.DropForeignKey(
                name: "FK_Output_Orders",
                table: "Output");

            migrationBuilder.DropForeignKey(
                name: "FK_OutputItems_ProductsSale",
                table: "OutputItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Seller_ProductsSale",
                table: "Seller");

            migrationBuilder.DropForeignKey(
                name: "FK_Seller_Users",
                table: "Seller");

            migrationBuilder.DropTable(
                name: "ChallengeReward14072025s");

            migrationBuilder.DropTable(
                name: "PeerChallenge14072025s");

            migrationBuilder.DropTable(
                name: "UserChallenge14072025s");

            migrationBuilder.DropTable(
                name: "Challenge14072025s");

            migrationBuilder.DropIndex(
                name: "IX_Seller_ProductSaleID",
                table: "Seller");

            migrationBuilder.DropIndex(
                name: "IX_Seller_UserID",
                table: "Seller");

            migrationBuilder.DropIndex(
                name: "IX_OutputItems_ProductSaleID",
                table: "OutputItems");

            migrationBuilder.DropIndex(
                name: "IX_Output_BuyerID",
                table: "Output");

            migrationBuilder.DropIndex(
                name: "IX_Output_OrderID",
                table: "Output");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_OrderID",
                table: "OrderItems");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_ProductSaleID",
                table: "OrderItems");
        }
    }
}
