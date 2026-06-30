using HacomShop.Web.Models;
using System.ComponentModel;

namespace HacomShop.Web.Interfaces
{
    public interface IContactRepository
    {
        Task AddContactAsync(Contact contact);
        Task<IEnumerable<Contact>> GetAllContactsAsync();
        Task<Contact> GetContactByIdAsync(int id);
        Task UpdateContactStatusAsync(int id, bool status);
        Task DeleteContactAsync(int id);
        Task<ContactSetting> GetContactSettingAsync();
        Task UpdateContactSettingAsync(ContactSetting setting);
        Task<IEnumerable<Contact>> SearchContactsAsync(string phone, bool? status);
    }
}
