using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab3_CRM
{
    public class FirmManager
    {
        private readonly List<Firm> _firms;

        public FirmManager()
        {
            _firms = new List<Firm>();
        }

        // Добавить фирму в менеджер
        public void AddFirm(Firm firm)
        {
            if (firm == null)
                throw new ArgumentNullException(nameof(firm));
            _firms.Add(firm);
        }

        // Получить все фирмы
        // Наружу — только чтение; добавлять фирмы можно только методом AddFirm.
        public IReadOnlyList<Firm> GetAll()
        {
            return _firms.AsReadOnly();
        }

       

        //Фильтр по городу
        public List<Firm> FilterByTown(string town)
        {
            return _firms.Where(f => f.Town == town).ToList();
        }

        //Фильтр по наличию контакта определенного типа
        public List<Firm> FilterByContactType(ContType type)
        {
            return _firms.Where(f => f.ExistContactType(type)).ToList();
        }

        //Фильтр по контакту в заданный период
        public List<Firm> FilterByContactPeriod(DateTime start, DateTime end)
        {
            return _firms.Where(f => f.ExistContactInPeriod(start, end)).ToList();
        }

        

        //Проставить значение пользовательского поля для списка фирм
        public void SetFieldForFirms(IEnumerable<Firm> firms, string fieldName, string value)
        {
            foreach (var firm in firms)
            {
                firm.SetField(fieldName, value);
            }
        }

        //Добавить контакт сразу нескольким фирмам (клонируя образец)
        public void AddContactToFirms(IEnumerable<Firm> firms, Contact contactTemplate)
        {
            foreach (var firm in firms)
            {
                
                firm.AddContact(contactTemplate.Clone());
            }
        }
    }
}