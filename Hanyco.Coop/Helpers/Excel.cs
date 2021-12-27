using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Hanyco.Coop.Models;
using MD.PersianDateTime.Standard;

namespace Hanyco.Coop.Helpers
{
    public class Excel
    {
        public static XLWorkbook ExportToExcel(List<ReviewVM> reviewVM)
        {
            //using (MemoryStream mem = new MemoryStream())
            //{
            //    using (WordprocessingDocument wordDocument = WordprocessingDocument.Create(mem, WordprocessingDocumentType.Document, true))
            //    {
            //        MainDocumentPart mainPart = wordDocument.AddMainDocumentPart();

            //        // Create the document structure and add some text.
            //        mainPart.Document = new Document();
            //        Body docBody = new Body();

                  
                    

            //    }
            //}
            var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Export");
            ws.RightToLeft = true;

            bool isCreateMasterHeader = false;
            var row = 1;
            var col = 0;
            foreach (var r in reviewVM)
            {

                if (isCreateMasterHeader == false)
                {
                    col = 1;
                    ws.Cell(row, col).Value = "کد درخواست";
                    col++;
                    ws.Cell(row, col).Value = "نام و نام خانوادگی";
                    col++;
                    ws.Cell(row, col).Value = "نام پدر";
                    col++;
                    ws.Cell(row, col).Value = "جنسیت";
                    col++;
                    ws.Cell(row, col).Value = "تاریخ تولد";
                    col++;
                    ws.Cell(row, col).Value = "محل تولد";
                    col++;
                    ws.Cell(row, col).Value = "کد ملی";
                    col++;
                    ws.Cell(row, col).Value = "شماره شناسنامه";
                    col++;
                    ws.Cell(row, col).Value = "ملیت";
                    col++;
                    ws.Cell(row, col).Value = "مذهب";
                    col++;
                    ws.Cell(row, col).Value = "وضعیت تاهل";
                    col++;
                    ws.Cell(row, col).Value = "تلفن منزل";
                    col++;
                    ws.Cell(row, col).Value = "تلفن همراه";
                    col++;
                    ws.Cell(row, col).Value = "ایمیل شخصی";
                    col++;
                    ws.Cell(row, col).Value = "وضعیت نظام وظیفه";
                    col++;
                    ws.Cell(row, col).Value = "محله";
                    col++;
                    ws.Cell(row, col).Value = "خیابان";
                    col++;
                    ws.Cell(row, col).Value = "پلاک";
                    col++;
                    ws.Cell(row, col).Value = "کد پستی";
                    col++;
                    ws.Cell(row, col).Value = "آدرس";
                    col++;
                    ws.Cell(row, col).Value = "شناخت از سازمان";
                    col++;
                    ws.Cell(row, col).Value = "بیماری خاص";
                    col++;
                    ws.Cell(row, col).Value = "سابقه عضویت مراکز علمی";
                    col++;
                    ws.Cell(row, col).Value = "زندان";
                    col++;
                    ws.Cell(row, col).Value = "سابقه عضویت نهاد";
                    col++;
                    ws.Cell(row, col).Value = "ضمانت نامه";
                    col++;
                    ws.Cell(row, col).Value = "امکان کار دائم";
                    col++;
                    ws.Cell(row, col).Value = "امکان ماموریت";
                    col++;
                    ws.Cell(row, col).Value = "حقوق درخواستی";
                    col++;
                    ws.Cell(row, col).Value = "گواهینامه";
                    col++;
                    ws.Cell(row, col).Value = "سن";
                    col++;
                    ws.Cell(row, col).Value = "اطلاعات خانوادگی";
                    col++;
                    ws.Cell(row, col).Value = "اطلاعات تحصیلی";
                    col++;
                    ws.Cell(row, col).Value = "سابقه کار";
                    col++;
                    ws.Cell(row, col).Value = "مهارت ها";


                    isCreateMasterHeader = true;
                }
                row++;
                col = 1;
                ws.Cell(row, col).Value = $"{r.RequestId}";
                col++;
                ws.Cell(row, col).Value = $"{r.Firstname} {r.Lastname}";
                col++;
                ws.Cell(row, col).Value = $"{r.FatherName}";
                col++;
                ws.Cell(row, col).Value = $"{r.Gender}";
                col++;
                ws.Cell(row, col).Value = $"{new PersianDateTime(Convert.ToDateTime(r.Birthday)).ToShortDateString()}";
                col++;
                ws.Cell(row, col).Value = $"{r.BirthLocation}";
                col++;
                ws.Cell(row, col).Value = $"{r.NationalCode}";
                col++;
                ws.Cell(row, col).Value = $"{r.IdentitySerialNumber}";
                col++;
                ws.Cell(row, col).Value = $"{r.Nationality}";
                col++;
                ws.Cell(row, col).Value = $"{r.Religion}";
                col++;
                ws.Cell(row, col).Value = $"{r.MaritalStatus}";
                col++;
                ws.Cell(row, col).Value = $"{r.TelNumber}";
                col++;
                ws.Cell(row, col).Value = $"{r.Phonenumber}";
                col++;
                ws.Cell(row, col).Value = $"{r.Email}";
                col++;
                ws.Cell(row, col).Value = $"{r.MilitaryServiceStatus}";
                col++;
                ws.Cell(row, col).Value = $"{r.District}";
                col++;
                ws.Cell(row, col).Value = $"{r.City}";
                col++;
                ws.Cell(row, col).Value = $"{r.Number}";
                col++;
                ws.Cell(row, col).Value = $"{r.ZipCode}";
                col++;
                ws.Cell(row, col).Value = $"{r.Address}";
                col++;
                ws.Cell(row, col).Value = $"{r.KnowledgeOfTheOrganization}";
                col++;
                ws.Cell(row, col).Value = $"{r.SpecialDisease}";
                col++;
                ws.Cell(row, col).Value = $"{r.HistoryOfMembershipInScientificCenters}";
                col++;
                ws.Cell(row, col).Value = $"{r.DetentionHistory}";
                col++;
                ws.Cell(row, col).Value = $"{r.NgoMembershipHistory}";
                col++;
                ws.Cell(row, col).Value = $"{r.PossibilityOfGuarantee}";
                col++;
                ws.Cell(row, col).Value = $"{r.PossibilityOfPermanentWork}";
                col++;
                ws.Cell(row, col).Value = $"{r.MissionPreparation}";
                col++;
                ws.Cell(row, col).Value = $"{r.RequestedSalary}";
                col++;
                ws.Cell(row, col).Value = $"{r.DrivingLicense}";
                col++;
                ws.Cell(row, col).Value = $"{Math.Ceiling(DateTime.Now.Subtract(Convert.ToDateTime(r.Birthday)).TotalDays / 365)}";
                col++;
                ws.Cell(row, col).Value = r.FamilyInformation == null ? "" : string.Join(Environment.NewLine, r.FamilyInformation.Select(o => $"{o.Firstname} {o.Lastname} - {o.Relationship} - {(o.Job == null ? "" : $"{o.Job }")} {(new PersianDateTime(o.Birth).ToShortDateString())} "));
                col++;
                ws.Cell(row, col).Value = r.EducationInfos == null ? "" : string.Join(Environment.NewLine, r.EducationInfos.Select(o => $"{(o.FieldOfStudy != null ? $"{o.FieldOfStudy.Name}" : "")}{(o.AcademicOrientation != null ? $"-{o.AcademicOrientation.Name}" : "")} {(new PersianDateTime(o.Date).ToShortDateString())}"));
                col++;
                ws.Cell(row, col).Value = r.WorkExperiences == null ? "" : string.Join(Environment.NewLine, r.WorkExperiences.Select(w => $"{w.CompanyName}-{w.OrganizationalPosition} {(w.Tel != null ? $"-{w.Tel}" : "")}"));
                col++;
                ws.Cell(row, col).Value = r.Skills == null ? "" : string.Join(Environment.NewLine, r.Skills.Select(s => $"{s.SkillName}-{s.SkillLevel}"));

            }

            foreach (var i in ws.Cells())
            {
                i.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            }

            var range = ws.Range(1, 1, reviewVM.Count + 1, col);

            // create the actual table
            var table = range.CreateTable();

            // apply style
            table.Theme = XLTableTheme.TableStyleDark2;
            ws.Columns().AdjustToContents();
            return wb;
        }

    }
}
