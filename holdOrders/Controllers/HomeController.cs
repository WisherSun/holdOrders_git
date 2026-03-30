using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing.Charts;
using holdOrders.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace holdOrders.Controllers
{
    public class HomeController : Controller
    {
        HoldOrdersContext db = new HoldOrdersContext();
        public ActionResult HoldOrdersTable(string orderId, string productName)
        {
            var query = db.HoldOrders.AsQueryable();

            // Фільтр по № замовлення
            if (!string.IsNullOrEmpty(orderId))
            {
                query = query.Where(x => x.OrderID.Contains(orderId));
            }

            var rawData = query.ToList();
                
            return View(rawData);
        }

        [HttpGet]
        public ActionResult ExportToExcel()
        {
            var data = db.HoldOrders.ToList();

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("HoldOrders");

                // 🔹 Заголовки (1 рядок)
                string[] headers = new string[]
                {
            "№ заказа",
            "Заказчик",
            "ID заказчика",
            "К-во",
            "Дата создания заказа",
            "Дата доставки заказчику",
            "Наименование продукции",
            "№ ТК CBS",
            "№ ревизии ТК",
            "№ ТК Аксесс",
            "№ клише",
            "Статус клише",
            "№ штанцформы",
            "Статус штанцформы",
            "№ доп.клише",
            "Статус доп.клише",
            "Экономист логин",
            "Экономист ФИО"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cell(1, i + 1).Value = headers[i];
                }

                // 🔹 Дані
                int row = 2;
                

                foreach (var item in data)
                {
                    ws.Cell(row, 1).Value = item.OrderID;
                    ws.Cell(row, 2).Value = item.Name;
                    ws.Cell(row, 3).Value = item.CustID;
                    ws.Cell(row, 4).Value = item.TotalItemsRequired;

                    // 📅 Дати як DateTime (ВАЖЛИВО!)
                    ws.Cell(row, 5).Value = item.DateEntered;
                    ws.Cell(row, 6).Value = item.DueDate;

                    ws.Cell(row, 7).Value = item.SpecID;
                    ws.Cell(row, 8).Value = item.ProductLink;
                    ws.Cell(row, 9).Value = item.RevisionNumber;
                    ws.Cell(row, 10).Value = item.CADDrawingID;
                    ws.Cell(row, 11).Value = item.Clishe;
                    ws.Cell(row, 13).Value = item.ClisheStatus;
                    ws.Cell(row, 15).Value = item.DieCut;
                    ws.Cell(row, 16).Value = item.DieCutStatus;
                    ws.Cell(row, 12).Value = item.BMC;
                    ws.Cell(row, 14).Value = item.BMCStatus;
                    ws.Cell(row, 17).Value = item.SalesCode;
                    ws.Cell(row, 18).Value = item.RepName;

                    row++;
                }

                // 🔥 СТИЛІЗАЦІЯ

                // Жирний заголовок
                ws.Row(1).Style.Font.Bold = true;

                // Автоширина колонок
                ws.Columns().AdjustToContents();

                // Фільтр (як в Excel)
                ws.RangeUsed().SetAutoFilter();

                // Формат дати
                ws.Column(6).Style.DateFormat.Format = "dd.MM.yyyy";
                ws.Column(7).Style.DateFormat.Format = "dd.MM.yyyy";

                // Закріпити верхній рядок
                ws.SheetView.FreezeRows(1);

                // 🔹 Повернення файлу
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);

                    return File(
                        stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "HoldOrders.xlsx"
                    );
                }
            }
        }
    
    }


}