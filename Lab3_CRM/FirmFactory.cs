using System;
using System.Collections.Generic;

namespace Lab3_CRM
{
    public class FirmFactory
    {
        // Фабрика хранит имена полей
        private readonly List<string> _fieldNames;

        // И хранит тип, который мы передали ей в конструктор
        private readonly SbFirmType _mainType;

        public FirmFactory(SbFirmType mainType)
        {
            if (mainType == null)
                throw new ArgumentNullException(nameof(mainType));
            if (!mainType.IsMain)
                throw new ArgumentException("Фабрике нужен тип Основного подразделения.", nameof(mainType));
            _mainType = mainType;
            _fieldNames = new List<string> { "Field1", "Field2", "Field3", "Field4", "Field5" };
        }

        // Имена полей фабрики можно только читать — изменить их снаружи нельзя.
        public IReadOnlyList<string> FldNames { get { return _fieldNames.AsReadOnly(); } }

        public Firm Create(string name, string town, DateTime dateIn)
        {
            // Создаём фирму с базовыми данными и пустыми контейнерами
            Firm firm = new Firm(name, town, dateIn, CreateUsrFieldCol(), CreateSbFirmCol());

            // Добавляем пользовательские поля
            foreach (var field in _fieldNames)
            {
                firm.AddField(field);
            }

            // Создаём Основное подразделение
            SubFirm mainSubFirm = new SubFirm("Головной офис", _mainType);
            firm.AddSubFirm(mainSubFirm);

            return firm;
        }

        // ЕДИНСТВЕННОЕ место, где выбирается способ хранения данных фирмы.
        // Чтобы через несколько лет хранить поля не в Dictionary, а, например, в Hashtable,
        // достаточно вернуть здесь другую реализацию интерфейса (или переопределить метод
        // в классе-наследнике фабрики). Классы Firm и SubFirm при этом не меняются.
        protected virtual IUsrFieldCol CreateUsrFieldCol()
        {
            return new DictUsrFieldCol();
        }

        protected virtual ISbFirmCol CreateSbFirmCol()
        {
            return new ListSbFirmCol();
        }
    }
}
