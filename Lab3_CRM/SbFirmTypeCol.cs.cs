using System.Collections.Generic;

namespace Lab3_CRM
{
    // Коллекциятипов подразделений
    public class SbFirmTypeCol
    {
        private readonly List<SbFirmType> _types;

        public SbFirmTypeCol()
        {
            _types = new List<SbFirmType>();
        }

        public void Add(SbFirmType type)
        {
            _types.Add(type);
        }

        // Метод для получения Основного типа IsMain == true
        public SbFirmType GetMainType()
        {
            return _types.Find(t => t.IsMain);
        }
    }
}