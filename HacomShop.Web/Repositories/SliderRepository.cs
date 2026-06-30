using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace HacomShop.Web.Repositories
{
    public class SliderRepository : ISliderRepository
    {
        private readonly HacomDbContext _context;

        public SliderRepository(HacomDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Slider>> GetActiveSlidersAsync()
        {
            return await _context.Sliders
                .Where(s => s.HienThi)
                .OrderBy(s => s.ThuTu)
                .ToListAsync();
        }

        public async Task<IEnumerable<Slider>> GetAllSlidersAsync()
        {
            return await _context.Sliders
                .OrderBy(s => s.ThuTu)
                .ToListAsync();
        }

        public async Task<Slider> GetByIdAsync(int id)
        {
            return await _context.Sliders.FindAsync(id);
        }

        public async Task AddAsync(Slider slider)
        {
            _context.Sliders.Add(slider);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Slider slider)
        {
            _context.Entry(slider).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var slider = await _context.Sliders.FindAsync(id);
            if (slider != null)
            {
                _context.Sliders.Remove(slider);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateStatusAsync(int id, bool status)
        {
            var slider = await _context.Sliders.FindAsync(id);
            if (slider != null)
            {
                slider.HienThi = status;
                await _context.SaveChangesAsync();
            }
        }
    }
}