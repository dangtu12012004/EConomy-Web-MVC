using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace HacomShop.Web.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly HacomDbContext _context;
        public ContactRepository(HacomDbContext context) => _context = context;

        public async Task AddContactAsync(Contact contact)
        {
            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Contact>> GetAllContactsAsync() =>
            await _context.Contacts.OrderByDescending(x => x.NgayGui).ToListAsync();

        public async Task<ContactSetting> GetContactSettingAsync() =>
            await _context.ContactSettings.FirstOrDefaultAsync() ?? new ContactSetting
            {
                Address = "131 Lê Thanh Nghị, Hà Nội",
                Hotline = "1900 1903",
                Email = "info@hacom.com.vn"
            };

        public async Task UpdateContactSettingAsync(ContactSetting setting)
        {
            var exist = await _context.ContactSettings.FirstOrDefaultAsync();
            if (exist == null) _context.ContactSettings.Add(setting);
            else
            {
                exist.Address = setting.Address; exist.Hotline = setting.Hotline;
                exist.Email = setting.Email; exist.WorkingHours = setting.WorkingHours;
                exist.GoogleMapUrl = setting.GoogleMapUrl;
            }
            await _context.SaveChangesAsync();
        }

        public async Task UpdateContactStatusAsync(int id, bool status)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact != null)
            {
                contact.DaXuLy = status; // Cập nhật field
                await _context.SaveChangesAsync(); // CỰC KỲ QUAN TRỌNG: Phải có dòng này để lưu vào SQL
            }
        }

        public async Task<Contact> GetContactByIdAsync(int id) => await _context.Contacts.FindAsync(id);
        public async Task DeleteContactAsync(int id)
        {
            var c = await _context.Contacts.FindAsync(id);
            if (c != null) { _context.Contacts.Remove(c); await _context.SaveChangesAsync(); }
        }
        public async Task<IEnumerable<Contact>> SearchContactsAsync(string phone, bool? status)
        {
            IQueryable<Contact> query = _context.Contacts;

            // Lọc theo số điện thoại (nếu có nhập)
            if (!string.IsNullOrEmpty(phone))
            {
                query = query.Where(x => x.SoDienThoai.Contains(phone));
            }

            // Lọc theo trạng thái (nếu có chọn)
            if (status.HasValue)
            {
                query = query.Where(x => x.DaXuLy == status.Value);
            }

            return await query.OrderByDescending(x => x.NgayGui).ToListAsync();
        }
    }
}
