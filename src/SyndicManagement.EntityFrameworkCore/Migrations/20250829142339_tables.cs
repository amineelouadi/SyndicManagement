using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SyndicManagement.Migrations
{
    /// <inheritdoc />
    public partial class tables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppCoproprietaires",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telephone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Adresse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CodePostal = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ville = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstProprietaireOccupant = table.Column<bool>(type: "bit", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateModification = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppCoproprietaires", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppImmeubles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Adresse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CodePostal = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ville = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NombreEtages = table.Column<int>(type: "int", nullable: false),
                    DateConstruction = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateModification = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppImmeubles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppAppartements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numero = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Etage = table.Column<int>(type: "int", nullable: false),
                    Surface = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NombrePieces = table.Column<int>(type: "int", nullable: false),
                    Tantiemes = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateModification = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImmeubleId = table.Column<int>(type: "int", nullable: false),
                    CoproprietaireId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppAppartements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppAppartements_AppCoproprietaires_CoproprietaireId",
                        column: x => x.CoproprietaireId,
                        principalTable: "AppCoproprietaires",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AppAppartements_AppImmeubles_ImmeubleId",
                        column: x => x.ImmeubleId,
                        principalTable: "AppImmeubles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppCharges",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Libelle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Montant = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DateCharge = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateEcheance = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Statut = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumeroFacture = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateModification = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImmeubleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppCharges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppCharges_AppImmeubles_ImmeubleId",
                        column: x => x.ImmeubleId,
                        principalTable: "AppImmeubles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssembleeGenerale",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    DateAssemblee = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Lieu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OrdreJour = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Statut = table.Column<int>(type: "int", nullable: false),
                    ProcesVerbal = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateModification = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImmeubleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssembleeGenerale", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssembleeGenerale_AppImmeubles_ImmeubleId",
                        column: x => x.ImmeubleId,
                        principalTable: "AppImmeubles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppChargeRepartitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MontantDu = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MontantPaye = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DatePaiement = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatutPaiement = table.Column<int>(type: "int", nullable: false),
                    Commentaire = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateModification = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ChargeId = table.Column<int>(type: "int", nullable: false),
                    CoproprietaireId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppChargeRepartitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppChargeRepartitions_AppCharges_ChargeId",
                        column: x => x.ChargeId,
                        principalTable: "AppCharges",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AppChargeRepartitions_AppCoproprietaires_CoproprietaireId",
                        column: x => x.CoproprietaireId,
                        principalTable: "AppCoproprietaires",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Vote",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sujet = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Decision = table.Column<int>(type: "int", nullable: false),
                    Commentaire = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateVote = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AssembleeGeneraleId = table.Column<int>(type: "int", nullable: false),
                    CoproprietaireId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vote", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vote_AppCoproprietaires_CoproprietaireId",
                        column: x => x.CoproprietaireId,
                        principalTable: "AppCoproprietaires",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Vote_AssembleeGenerale_AssembleeGeneraleId",
                        column: x => x.AssembleeGeneraleId,
                        principalTable: "AssembleeGenerale",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppAppartements_CoproprietaireId",
                table: "AppAppartements",
                column: "CoproprietaireId");

            migrationBuilder.CreateIndex(
                name: "IX_AppAppartements_ImmeubleId",
                table: "AppAppartements",
                column: "ImmeubleId");

            migrationBuilder.CreateIndex(
                name: "IX_AppChargeRepartitions_ChargeId",
                table: "AppChargeRepartitions",
                column: "ChargeId");

            migrationBuilder.CreateIndex(
                name: "IX_AppChargeRepartitions_CoproprietaireId",
                table: "AppChargeRepartitions",
                column: "CoproprietaireId");

            migrationBuilder.CreateIndex(
                name: "IX_AppCharges_ImmeubleId",
                table: "AppCharges",
                column: "ImmeubleId");

            migrationBuilder.CreateIndex(
                name: "IX_AssembleeGenerale_ImmeubleId",
                table: "AssembleeGenerale",
                column: "ImmeubleId");

            migrationBuilder.CreateIndex(
                name: "IX_Vote_AssembleeGeneraleId",
                table: "Vote",
                column: "AssembleeGeneraleId");

            migrationBuilder.CreateIndex(
                name: "IX_Vote_CoproprietaireId",
                table: "Vote",
                column: "CoproprietaireId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppAppartements");

            migrationBuilder.DropTable(
                name: "AppChargeRepartitions");

            migrationBuilder.DropTable(
                name: "Vote");

            migrationBuilder.DropTable(
                name: "AppCharges");

            migrationBuilder.DropTable(
                name: "AppCoproprietaires");

            migrationBuilder.DropTable(
                name: "AssembleeGenerale");

            migrationBuilder.DropTable(
                name: "AppImmeubles");
        }
    }
}
