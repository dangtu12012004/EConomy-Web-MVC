using HacomShop.Web.Models.ViewModels;
using System.Collections.Generic;

namespace HacomShop.Web.Interfaces
{
    public interface IBaoHanhRepository
    {
        List<TraCuuBaoHanhViewModel> TraCuuBaoHanh(string keyword);
    }
}