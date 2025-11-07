using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebVanPhongPham.Data;
using WebVanPhongPham.Models;
using WebVanPhongPham.Models.Authentication;

namespace WebVanPhongPham.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authentication]
    public class LeaveMessageController : Controller
    {
        private readonly BtlwebContext _context;

        public LeaveMessageController(BtlwebContext context)
        {
            _context = context;
        }

        // GET: Admin/LeaveMessage
        public async Task<IActionResult> Index()
        {
            var btlwebContext = _context.LeaveMessages.Include(l => l.Customer);
            return View(await btlwebContext.ToListAsync());
        }

        // GET: Admin/LeaveMessage/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leaveMessage = await _context.LeaveMessages
                .Include(l => l.Customer)
                .FirstOrDefaultAsync(m => m.LeaveMessageId == id);
            if (leaveMessage == null)
            {
                return NotFound();
            }

            return View(leaveMessage);
        }

        // GET: Admin/LeaveMessage/Create
        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerAddress");
            return View();
        }

        // POST: Admin/LeaveMessage/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LeaveMessageId,LeaveMessageYourMessage,CustomerId")] LeaveMessage leaveMessage)
        {
            if (ModelState.IsValid)
            {
                _context.Add(leaveMessage);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerAddress", leaveMessage.CustomerId);
            return View(leaveMessage);
        }

        // GET: Admin/LeaveMessage/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leaveMessage = await _context.LeaveMessages.FindAsync(id);
            if (leaveMessage == null)
            {
                return NotFound();
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerAddress", leaveMessage.CustomerId);
            return View(leaveMessage);
        }

        // POST: Admin/LeaveMessage/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LeaveMessageId,LeaveMessageYourMessage,CustomerId")] LeaveMessage leaveMessage)
        {
            if (id != leaveMessage.LeaveMessageId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(leaveMessage);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LeaveMessageExists(leaveMessage.LeaveMessageId))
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
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerAddress", leaveMessage.CustomerId);
            return View(leaveMessage);
        }

        // GET: Admin/LeaveMessage/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leaveMessage = await _context.LeaveMessages
                .Include(l => l.Customer)
                .FirstOrDefaultAsync(m => m.LeaveMessageId == id);
            if (leaveMessage == null)
            {
                return NotFound();
            }

            return View(leaveMessage);
        }

        // POST: Admin/LeaveMessage/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var leaveMessage = await _context.LeaveMessages.FindAsync(id);
            if (leaveMessage != null)
            {
                _context.LeaveMessages.Remove(leaveMessage);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LeaveMessageExists(int id)
        {
            return _context.LeaveMessages.Any(e => e.LeaveMessageId == id);
        }
    }
}
