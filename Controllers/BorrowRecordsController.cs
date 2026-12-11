using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InventoryMvcApp.Data;
using InventoryMvcApp.Models;

namespace InventoryMvcApp.Controllers
{
    public class BorrowRecordsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BorrowRecordsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: BorrowRecords
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.BorrowRecords.Include(b => b.Borrower).Include(b => b.Equipment);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: BorrowRecords/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrowRecord = await _context.BorrowRecords
                .Include(b => b.Borrower)
                .Include(b => b.Equipment)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (borrowRecord == null)
            {
                return NotFound();
            }

            return View(borrowRecord);
        }

        // GET: BorrowRecords/Create
        public IActionResult Create()
        {
            ViewData["BorrowerId"] = new SelectList(_context.Borrowers, "Id", "FullName");
            ViewData["EquipmentId"] = new SelectList(_context.Equipments, "Id", "AssetTag");
            return View();
        }

        // POST: BorrowRecords/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,BorrowerId,EquipmentId,Quantity,BorrowDate,IsReturned")] BorrowRecord borrowRecord)
        {
            var equipment = await _context.Equipments.FindAsync(borrowRecord.EquipmentId);
            if (equipment == null)
            {
                ModelState.AddModelError("EquipmentId", "Selected equipment does not exist.");
            }
            else if (!equipment.IsOperational)
            {
                ModelState.AddModelError(string.Empty, "Cannot borrow: this equipment is under repair (not operational).");
            }
            else if (equipment.AvailableStock < borrowRecord.Quantity)
            {
                ModelState.AddModelError(string.Empty, $"Cannot borrow: only {equipment.AvailableStock} unit(s) available, but {borrowRecord.Quantity} requested.");
            }

            if (ModelState.IsValid)
            {
                equipment!.AvailableStock -= borrowRecord.Quantity;
                borrowRecord.IsReturned = false;
                _context.Add(borrowRecord);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BorrowerId"] = new SelectList(_context.Borrowers, "Id", "FullName", borrowRecord.BorrowerId);
            ViewData["EquipmentId"] = new SelectList(_context.Equipments, "Id", "ItemName", borrowRecord.EquipmentId);
            return View(borrowRecord);
        }

        // GET: BorrowRecords/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrowRecord = await _context.BorrowRecords.FindAsync(id);
            if (borrowRecord == null)
            {
                return NotFound();
            }
            ViewData["BorrowerId"] = new SelectList(_context.Borrowers, "Id", "FullName", borrowRecord.BorrowerId);
            ViewData["EquipmentId"] = new SelectList(_context.Equipments, "Id", "AssetTag", borrowRecord.EquipmentId);
            return View(borrowRecord);
        }

        // POST: BorrowRecords/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,BorrowerId,EquipmentId,Quantity,BorrowDate,IsReturned")] BorrowRecord borrowRecord)
        {
            if (id != borrowRecord.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(borrowRecord);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BorrowRecordExists(borrowRecord.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["BorrowerId"] = new SelectList(_context.Borrowers, "Id", "FullName", borrowRecord.BorrowerId);
            ViewData["EquipmentId"] = new SelectList(_context.Equipments, "Id", "AssetTag", borrowRecord.EquipmentId);
            return View(borrowRecord);
        }

        // GET: BorrowRecords/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrowRecord = await _context.BorrowRecords
                .Include(b => b.Borrower)
                .Include(b => b.Equipment)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (borrowRecord == null)
            {
                return NotFound();
            }

            return View(borrowRecord);
        }

        // POST: BorrowRecords/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var borrowRecord = await _context.BorrowRecords.FindAsync(id);
            if (borrowRecord != null)
            {
                _context.BorrowRecords.Remove(borrowRecord);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var record = await _context.BorrowRecords
                .Include(r => r.Equipment)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (record == null) return NotFound();

            if (!record.IsReturned)
            {
                record.IsReturned = true;
                if (record.Equipment != null)
                {
                    record.Equipment.AvailableStock += record.Quantity;
                }
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool BorrowRecordExists(int id)
        {
            return _context.BorrowRecords.Any(e => e.Id == id);
        }
    }
}
