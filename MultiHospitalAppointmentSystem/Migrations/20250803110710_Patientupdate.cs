using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MultiHospitalAppointmentSystem.Migrations
{
    /// <inheritdoc />
    public partial class Patientupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Patients_PatientID1",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_PatientID1",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "RegistrationDate",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "PatientID1",
                table: "Appointments");

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "Patients",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "Patients",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Gender",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "Password",
                table: "Patients");

            migrationBuilder.AddColumn<DateTime>(
                name: "RegistrationDate",
                table: "Patients",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "PatientID1",
                table: "Appointments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PatientID1",
                table: "Appointments",
                column: "PatientID1");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Patients_PatientID1",
                table: "Appointments",
                column: "PatientID1",
                principalTable: "Patients",
                principalColumn: "PatientID");
        }
    }
}
