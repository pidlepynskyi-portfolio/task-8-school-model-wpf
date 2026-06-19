using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp.Service.CRUDCommand
{
    public interface ICRUDCommandService
    {
        Task AddItemAsync(object obj);
        Task EditItemAsync(object obj);
        Task DeleteItemAsync(object obj);
    }
}
