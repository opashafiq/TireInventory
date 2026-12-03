using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using TireInventory.Data;
using TireInventory.Helpers;
using TireInventory.Models;
using TireInventory.Models.ReportDtos;

namespace TireInventory.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public ReportsController(ApplicationDBContext context)
        {
            _context = context;
        }

        [HttpGet("GetdailyReport")]
        public async Task<ActionResult<List<DailyReportDto>>> GetdailyReport([FromQuery] DateTime? StartDate = null)
        {
            var reportRows = await _context.Database
                .SqlQuery<DailyReportRow>($"EXEC dbo.Sp_DailyReport @StartDate = {StartDate}")
                .ToListAsync();

            var result = reportRows.Select(row => new DailyReportDto
            {
                Date = row.Date.ToString("MM.dd.yyyy", CultureInfo.InvariantCulture),
                CategoryName = row.CategoryName,
                TotalAmount = row.TotalAmount,
                Paydate = row.Paydate?.ToString("MM.dd.yyyy", CultureInfo.InvariantCulture)
            }).ToList();

            return Ok(result);
        }

        private class DailyReportRow
        {
            public DateTime Date { get; set; }
            public string CategoryName { get; set; }
            public decimal TotalAmount { get; set; }
            public DateTime? Paydate { get; set; }
        }

        [HttpGet("GetdailyReportRange")]
        public async Task<ActionResult<List<DailyReportRangeDto>>> GetdailyReportRange(
            [FromQuery] DateTime? StartDate = null,
            [FromQuery] DateTime? EndDate = null)
        {
            var reportRows = await _context.Database
                .SqlQuery<DailyReportRangeRow>($"EXEC dbo.Sp_DailyReportDateRange @StartDate = {StartDate}, @EndDate = {EndDate}")
                .ToListAsync();

            var result = reportRows.Select(row => new DailyReportRangeDto
            {
                StartDate = row.StartDate.ToString("MM.dd.yyyy", CultureInfo.InvariantCulture),
                CategoryName = row.CategoryName,
                TotalAmount = row.TotalAmount,
                Paydate = row.Paydate?.ToString("MM.dd.yyyy", CultureInfo.InvariantCulture),
                EndDate = row.EndDate.ToString("MM.dd.yyyy", CultureInfo.InvariantCulture)
            }).ToList();

            return Ok(result);
        }

        private class DailyReportRangeRow
        {
            public DateTime StartDate { get; set; }
            public string CategoryName { get; set; }
            public decimal TotalAmount { get; set; }
            public DateTime? Paydate { get; set; }
            public DateTime EndDate { get; set; }
        }

        [HttpGet("GetdailyWeeklyReport")]
        public async Task<ActionResult<List<DailyWeeklyReportDto>>> GetdailyWeeklyReport(
            [FromQuery] DateTime? StartDate,
            [FromQuery] DateTime? EndDate)
        {
            var reportRows = await _context.Database
                .SqlQuery<DailyWeeklyReportRow>($"EXEC dbo.Sp_WeeklyReport @StartDate = {StartDate}, @EndDate = {EndDate}")
                .ToListAsync();

            var result = reportRows.Select(row => new DailyWeeklyReportDto
            {
                Date = row.Date.ToString("MM.dd.yyyy", CultureInfo.InvariantCulture),
                Credit = row.Credit,
                Cash = row.Cash,
                CreditCardVisa = row.CreditCardVisa,
                DEBITCARD = row.DEBITCARD,
                CHECKElectReg = row.CHECKElectReg,
                CreditCardMaster = row.CreditCardMaster,
                CreditCardDisc = row.CreditCardDisc,
                CreditCardAmex = row.CreditCardAmex,
                CrestFinance = row.CrestFinance,
                ProgFinance = row.ProgFinance
            }).ToList();

            return Ok(result);
        }

        private class DailyWeeklyReportRow
        {
            public DateTime Date { get; set; }
            public decimal Credit { get; set; }
            public decimal Cash { get; set; }
            public decimal CreditCardVisa { get; set; }
            public decimal DEBITCARD { get; set; }
            public decimal CHECKElectReg { get; set; }
            public decimal CreditCardMaster { get; set; }
            public decimal CreditCardDisc { get; set; }
            public decimal CreditCardAmex { get; set; }
            public decimal CrestFinance { get; set; }
            public decimal ProgFinance { get; set; }
        }

        [HttpGet("GetCheckRegisterReport")]
        public async Task<ActionResult<List<CheckRegisterReportDto>>> GetCheckRegisterReport(
            [FromQuery] DateTime? StartDate = null,
            [FromQuery] DateTime? EndDate = null)
        {
            var reportRows = await _context.Database
                .SqlQuery<CheckRegisterReportRow>($"EXEC dbo.Sp_CheckRegister @StartDate = {StartDate}, @EndDate = {EndDate}")
                .ToListAsync();

            var result = reportRows.Select(row => new CheckRegisterReportDto
            {
                tbip_Date = row.tbip_Date?.ToString("MM.dd.yyyy", CultureInfo.InvariantCulture),
                tbpn_PaymentName = row.tbpn_PaymentName,
                tbip_PayAmt = row.tbip_PayAmt
            }).ToList();

            return Ok(result);
        }

        private class CheckRegisterReportRow
        {
            public DateTime? tbip_Date { get; set; }
            public string tbpn_PaymentName { get; set; }
            public decimal tbip_PayAmt { get; set; }
        }

        [HttpGet("GetInvoiceData")]
        public async Task<ActionResult<List<InvoiceDataDto>>> GetInvoiceData(
            [FromQuery] DateTime? StartDate = null,
            [FromQuery] DateTime? EndDate = null)
        {
            var reportRows = await _context.Database
                .SqlQuery<InvoiceDataRow>($"EXEC dbo.Sp_InvoiceData @StartDate = {StartDate}, @EndDate = {EndDate}")
                .ToListAsync();

            var result = reportRows.Select(row => new InvoiceDataDto
            {
                tbip_Paymentname = row.tbip_Paymentname,
                InvoiceId = row.InvoiceId,
                Name = row.Name,
                InvoiceDate = row.InvoiceDate.ToString("MM.dd.yyyy", CultureInfo.InvariantCulture),
                Total = row.Total,
                CompanyName = row.CompanyName,
                TaxNumber = row.TaxNumber,
                Phone = row.Phone,
                Address = row.Address,
                Vehicle = row.Vehicle,
                Model = row.Model,
                Year = row.Year,
                Odometer = row.Odometer,
                TreadDepth = row.TreadDepth,
                License = row.License,
                Notes = row.Notes
            }).ToList();

            return Ok(result);
        }

        private class InvoiceDataRow
        {
            public string? tbip_Paymentname { get; set; }
            public long InvoiceId { get; set; }
            public string? Name { get; set; }
            public DateTime InvoiceDate { get; set; }
            public decimal Total { get; set; }
            public string? CompanyName { get; set; }
            public string? TaxNumber { get; set; }
            public string? Phone { get; set; }
            public string? Address { get; set; }
            public string? Vehicle { get; set; }
            public string? Model { get; set; }
            public string? Year { get; set; }
            public string? Odometer { get; set; }
            public string? TreadDepth { get; set; }
            public string? License { get; set; }
            public string? Notes { get; set; }
        }

        [HttpGet("GetPendingAmount")]
        public async Task<ActionResult<List<PendingAmountDto>>> GetPendingAmount()
        {
            var reportRows = await _context.Database
                .SqlQuery<PendingAmountRow>($"EXEC dbo.Sp_PendingAmt")
                .ToListAsync();

            var result = reportRows.Select(row => new PendingAmountDto
            {
                tbip_Paymentname = row.tbip_Paymentname,
                Id = row.Id,
                tbim_InvoiceIdRad = row.tbim_InvoiceIdRad,
                tbim_Name = row.tbim_Name,
                tbti_ComName = row.tbti_ComName,
                tbim_InvDate = row.tbim_InvDate.ToString("MM.dd.yyyy", CultureInfo.InvariantCulture),
                tbim_Total = row.tbim_Total,
                tbim_PaidAmt = row.tbim_PaidAmt,
                tbim_PayInfo = row.tbim_PayInfo,
                PayInfo = row.PayInfo
            }).ToList();

            return Ok(result);
        }

        private class PendingAmountRow
        {
            public string? tbip_Paymentname { get; set; }
            public long Id { get; set; }
            public long tbim_InvoiceIdRad { get; set; }
            public string? tbim_Name { get; set; }
            public string? tbti_ComName { get; set; }
            public DateTime tbim_InvDate { get; set; }
            public decimal tbim_Total { get; set; }
            public decimal tbim_PaidAmt { get; set; }
            public string? tbim_PayInfo { get; set; }
            public string? PayInfo { get; set; }
        }

        /// <summary>
        /// Returns ItemMaster rows for the specified CategoryId joined with Departments as OURPTotalDto.
        /// CategoryId matches ItemMaster.tbim_ItemCategoryId (department Id).
        /// Total = tbim_Qty * tbim_OURP (uses 0 when tbim_OURP is null).
        /// </summary>
        [HttpGet("GetTotalOURPByCategory/{categoryId:long}")]
        public async Task<ActionResult<List<OURPTotalDto>>> GetTotalOURPByCategory(long categoryId)
        {
            var query = _context.ItemMasters
                .Include(im => im.tbim_ItemCategory)
                .Where(im => im.tbim_ItemCategoryId == categoryId)
                .Select(im => new OURPTotalDto
                {
                    Category = im.tbim_ItemCategory != null ? im.tbim_ItemCategory.Tbid_DepartmentName : "Unassigned",
                    Size = im.tbim_Size ?? string.Empty,
                    Brand = im.tbim_Brand ?? string.Empty,
                    Series = im.tbim_Series ?? string.Empty,
                    Bolt = im.tbim_Bolt ?? string.Empty,
                    HoleS = im.tbim_HoleS ?? string.Empty,
                    Zone = im.tbim_Zone ?? string.Empty,
                    Qty = im.tbim_Qty,
                    OURP = im.tbim_OURP ?? 0m,
                    Total = (im.tbim_OURP ?? 0m) * im.tbim_Qty
                });

            var result = await query.ToListAsync();
            return Ok(result);
        }

        /// <summary>
        /// Returns total OURP per category (Total = sum(tbim_Qty * tbim_OURP)), grouped by tbim_ItemCategoryId.
        /// Category is Departments.Tbid_DepartmentName.
        /// </summary>
        [HttpGet("GetTotalOURP")]
        public async Task<ActionResult<List<TotalOURPDto>>> GetTotalOURP()
        {
            var grouped = _context.ItemMasters
                .AsNoTracking()
                .GroupBy(im => im.tbim_ItemCategoryId)
                .Select(g => new
                {
                    CategoryId = g.Key,
                    Total = g.Sum(i => (i.tbim_OURP ?? 0m) * i.tbim_Qty)
                });

            var result = await grouped
                .Join(
                    _context.Departments,
                    g => g.CategoryId,
                    d => d.Id,
                    (g, d) => new TotalOURPDto
                    {
                        Category = d.Tbid_DepartmentName,
                        Total = g.Total
                    })
                .ToListAsync();

            return Ok(result);
        }

        /// <summary>
        /// Returns distinct customers from InvoiceMaster and LayawayMaster.
        /// Distinct is based on LTRIM(Name), EmailAddress and Phone.
        /// Filters by tbim_InvDate using optional startDate and endDate query parameters.
        /// </summary>
        [HttpGet("GetCustomerList")]
        public async Task<ActionResult<List<CustomersDto>>> GetCustomerList(
            [FromQuery] DateTime? startDate = null, 
            [FromQuery] DateTime? endDate = null
            )
        {
            // Start with a base, un-executed query
            var queryInvoiceMaster = _context.InvoiceMasters.AsNoTracking();
            var queryLayawayMaster = _context.LayawayMasters.AsNoTracking();

            if (startDate.HasValue && endDate.HasValue)
            {
                queryInvoiceMaster = queryInvoiceMaster.Where(im => im.tbim_InvDate >= startDate.Value && im.tbim_InvDate <= endDate.Value);
                queryLayawayMaster = queryLayawayMaster.Where(lm => lm.tbim_InvDate >= startDate.Value && lm.tbim_InvDate <= endDate.Value);
            }
            else if (startDate.HasValue)
            {
                queryInvoiceMaster = queryInvoiceMaster.Where(im => im.tbim_InvDate >= startDate.Value);
                queryLayawayMaster = queryLayawayMaster.Where(lm => lm.tbim_InvDate >= startDate.Value);
            }
            else if (endDate.HasValue)
            {
                queryInvoiceMaster = queryInvoiceMaster.Where(im => im.tbim_InvDate <= endDate.Value);
                queryLayawayMaster = queryLayawayMaster.Where(lm => lm.tbim_InvDate <= endDate.Value);
            }
            else
            {
                queryInvoiceMaster = queryInvoiceMaster.Take(1000); // Limit to 1000 if no date filters are provided
                queryLayawayMaster = queryLayawayMaster.Take(1000); // Limit to 1000 if no date filters are provided
            }


            var invoicesQuery = queryInvoiceMaster
                .Select(im => new { Name = im.tbim_Name, Email = im.tbim_EmailAddress, Phone = im.tbim_Phone });


            var layawaysQuery = queryLayawayMaster
                .Select(l => new { Name = l.tbim_Name, Email = l.tbim_EmailAddress, Phone = l.tbim_Phone });

            var unionList = await invoicesQuery
                .Union(layawaysQuery)
                .ToListAsync();

            var customers = unionList
                .Select(x => new CustomersDto
                {
                    Name = (x.Name ?? string.Empty).TrimStart(),
                    EmailAddress = x.Email ?? string.Empty,
                    Phone = x.Phone ?? string.Empty
                })
                .GroupBy(c => new { c.Name, c.EmailAddress, c.Phone })
                .Select(g => g.First())
                .ToList();

            return Ok(customers);
        }

        /// <summary>
        /// New tire sales report.
        /// Inner join InvoiceMaster and InvoiceDetails.
        /// Filters by optional date range (InvoiceMaster.tbim_InvDate), Brand and Size.
        /// Only InvoiceDetails with tbid_DepartmentName == "New Tires" are included.
        /// Groups by department, size and brand and returns summed quantity.
        /// </summary>
        [HttpGet("GetTireSaleReport")]
        public async Task<ActionResult<List<NewTireSaleDto>>> GetTireSaleReport(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] string Brand = null,
            [FromQuery] string Size = null)
        {
            // Start with a base, un-executed query
            var queryInvoiceMaster = _context.InvoiceMasters.AsNoTracking();

            if (startDate.HasValue && endDate.HasValue)
            {
                queryInvoiceMaster = queryInvoiceMaster.Where(im => im.tbim_InvDate >= startDate.Value && im.tbim_InvDate <= endDate.Value);
            }
            else if (startDate.HasValue)
            {
                queryInvoiceMaster = queryInvoiceMaster.Where(im => im.tbim_InvDate >= startDate.Value);
            }
            else if (endDate.HasValue)
            {
                queryInvoiceMaster = queryInvoiceMaster.Where(im => im.tbim_InvDate <= endDate.Value);
            }
            else
            {
                if (Brand == null && Size == null)
                {
                    queryInvoiceMaster = queryInvoiceMaster.Take(1000); // Limit to 1000 if no date filters are provided
                }
            }

            var query = from det in _context.InvoiceDetails.AsNoTracking()
                        join inv in queryInvoiceMaster on det.tbid_InvoiceId equals inv.Id
                        where det.tbid_DepartmentName == "New Tires"
                              && (string.IsNullOrEmpty(Brand) || det.tbid_Brand == Brand)
                              && (string.IsNullOrEmpty(Size) || det.tbid_Size == Size)
                        group det by new
                        {
                            Category = det.tbid_DepartmentName ?? "Unassigned",
                            Brand = det.tbid_Brand ?? string.Empty,
                            Size = det.tbid_Size ?? string.Empty
                        } into g
                        select new NewTireSaleDto
                        {
                            Category = g.Key.Category,
                            Brand = g.Key.Brand,
                            Size = g.Key.Size,
                            Qty = g.Sum(x => x.tbid_Qty)
                        };

            var result = await query.ToListAsync();

            // Export parameter reserved for future export behavior; currently ignored.
            return Ok(result);
        }

        /// <summary>
        /// New wheels sales report.
        /// Inner join InvoiceMaster and InvoiceDetails.
        /// Filters by optional date range (InvoiceMaster.tbim_InvDate), Brand, Size, Bolt and Series.
        /// Only InvoiceDetails with tbid_DepartmentName == "New Wheels" are included.
        /// Groups by department, size, brand, series and bolt and returns summed quantity.
        /// </summary>
        [HttpGet("GetWheelSaleReport")]
        public async Task<ActionResult<List<NewWheelsSaleDto>>> GetWheelSaleReport(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] string Brand = null,
            [FromQuery] string Size = null,
            [FromQuery] string Bolt = null,
            [FromQuery] string Series = null)
        {
            // Start with a base, un-executed query
            var queryInvoiceMaster = _context.InvoiceMasters.AsNoTracking();
            if (startDate.HasValue && endDate.HasValue)
            {
                queryInvoiceMaster = queryInvoiceMaster.Where(im => im.tbim_InvDate >= startDate.Value && im.tbim_InvDate <= endDate.Value);
            }
            else if (startDate.HasValue)
            {
                queryInvoiceMaster = queryInvoiceMaster.Where(im => im.tbim_InvDate >= startDate.Value);
            }
            else if (endDate.HasValue)
            {
                queryInvoiceMaster = queryInvoiceMaster.Where(im => im.tbim_InvDate <= endDate.Value);
            }
            else
            {
                if (Brand == null && Size == null && Bolt == null && Series == null)
                {
                    queryInvoiceMaster = queryInvoiceMaster.Take(1000); // Limit to 1000 if no date filters are provided
                }
            }


            var query = from det in _context.InvoiceDetails.AsNoTracking()
                        join inv in queryInvoiceMaster on det.tbid_InvoiceId equals inv.Id
                        where det.tbid_DepartmentName == "New Wheels"
                              && (string.IsNullOrEmpty(Brand) || det.tbid_Brand == Brand)
                              && (string.IsNullOrEmpty(Size) || det.tbid_Size == Size)
                              && (string.IsNullOrEmpty(Bolt) || det.tbid_Bolt == Bolt)
                              && (string.IsNullOrEmpty(Series) || det.tbid_Series == Series)
                        group det by new
                        {
                            Category = det.tbid_DepartmentName ?? "Unassigned",
                            Size = det.tbid_Size ?? string.Empty,
                            Brand = det.tbid_Brand ?? string.Empty,
                            Series = det.tbid_Series ?? string.Empty,
                            Bolt = det.tbid_Bolt ?? string.Empty
                        } into g
                        select new NewWheelsSaleDto
                        {
                            Category = g.Key.Category,
                            Size = g.Key.Size,
                            Brand = g.Key.Brand,
                            Series = g.Key.Series,
                            Bolt = g.Key.Bolt,
                            Qty = g.Sum(x => x.tbid_Qty)
                        };

            var result = await query.ToListAsync();
            return Ok(result);
        }

        /// <summary>
        /// Sales summary report.
        /// Mirrors stored procedure logic:
        /// - if Category is null: group InvoiceDetails by department and size over date range
        /// - if Category provided: same but filtered by SD.tbid_ItemCategory = Category
        /// - compute AvgPrice as AVG(tbid_UnitPrice) and TotalQty as SUM(tbid_Qty)
        /// - when Category provided, retrieve MIN(tbim_OURP) from ItemMaster per size and left-join
        /// </summary>
        [HttpGet("GetSaleSummary")]
        public async Task<ActionResult<List<SalesSummaryDto>>> GetSaleSummary(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] long? Category = null)
        {
            // Start with a base, un-executed query
            var queryInvoiceMaster = _context.InvoiceMasters.AsNoTracking();
            if (startDate.HasValue && endDate.HasValue)
            {
                queryInvoiceMaster = queryInvoiceMaster.Where(im => im.tbim_InvDate >= startDate.Value && im.tbim_InvDate <= endDate.Value);
            }
            else if (startDate.HasValue)
            {
                queryInvoiceMaster = queryInvoiceMaster.Where(im => im.tbim_InvDate >= startDate.Value);
            }
            else if (endDate.HasValue)
            {
                queryInvoiceMaster = queryInvoiceMaster.Where(im => im.tbim_InvDate <= endDate.Value);
            }
            else
            {
                if (Category == null)
                {
                    queryInvoiceMaster = queryInvoiceMaster.Take(1000); // Limit to 1000 if no date filters are provided
                }
            }

            // Base grouped query following the stored procedure grouping
            var baseQuery = from sd in _context.InvoiceDetails.AsNoTracking()
                            join sm in queryInvoiceMaster on sd.tbid_InvoiceId equals sm.Id
                            where (!Category.HasValue || sd.tbid_ItemCategory == Category.Value)
                            group sd by new
                            {
                                CategoryName = sd.tbid_DepartmentName ?? string.Empty,
                                Size = sd.tbid_Size ?? string.Empty
                            } into g
                            select new
                            {
                                CategoryName = g.Key.CategoryName,
                                Brand = (string)null,
                                Size = g.Key.Size,
                                TotalQty = g.Sum(x => x.tbid_Qty),
                                AvgPrice = g.Average(x => x.tbid_UnitPrice)
                            };

            var saleSummary = await baseQuery
                .OrderByDescending(x => x.TotalQty)
                .ToListAsync();

            // Build OURP lookup only when Category is provided (matches stored procedure behavior)
            Dictionary<string, decimal> ourpBySize = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            // only populate when Category provided
            if (Category.HasValue)
            {
                var ourpList = await _context.ItemMasters
                    .AsNoTracking()
                    .Where(im => im.tbim_ItemCategoryId == Category.Value)
                    .GroupBy(im => im.tbim_Size)
                    .Select(g => new { Size = g.Key ?? string.Empty, OURP = g.Min(i => i.tbim_OURP) })
                    .ToListAsync();

                foreach (var o in ourpList)
                    ourpBySize[o.Size ?? string.Empty] = o.OURP ?? 0m;
            }

            // Map to DTO and left-join OURP by Size (if present), default 0 when missing
            var result = saleSummary.Select(s => new SalesSummaryDto
            {
                CategoryName = s.CategoryName,
                Brand = null,
                Size = s.Size,
                TotalQty = s.TotalQty,
                AvgPrice = Math.Round(s.AvgPrice, 2),
                tbim_OURP = ourpBySize.TryGetValue(s.Size ?? string.Empty, out var v) ? v : 0m
            }).ToList();

            return Ok(result);
        }
    }
}
