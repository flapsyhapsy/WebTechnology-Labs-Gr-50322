using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GR50322.Domain.Models
{
    public class ResponseData<T>
    {
        public ResponseData() 
        { }
        // запрашиваемые данные
        public T? Data { get; set; }
        // признак успешного завершения запроса
        public bool Success { get; set; } = true;
        // сообщение в случае неуспешного завершения
        public string? ErrorMessage { get; set; }

    }
}
