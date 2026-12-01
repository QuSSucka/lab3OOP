using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lab3_CRM;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab3_CRM_Tests
{
    // Тесты пронумерованы: в обозревателе тестов и при запуске они идут по порядку
    // 01 → 14. Каждый тест независим (создаёт свою фирму), поэтому его можно
    // запустить и отдельно.
    [TestClass]
    public class FirmTests
    {
        [TestMethod]
        public void Test01_CreateFirm_WithMainSubFirm_And_5Fields()
        {
            // Arrange: Создаем тип основное и передаем его в конструктор Фабрики
            var mainType = new SbFirmType("Основное", true);
            var factory = new FirmFactory(mainType);

            // Act: Создаем фирму
            var firm = factory.Create("Рога и Копыта", "Москва", DateTime.Now);

            // Assert 1: Проверяем базовые свойства
            Assert.AreEqual("Рога и Копыта", firm.Name);
            // Проверяем, что Основное подразделение создалось (не равно null)
            var mainSubFirm = firm.GetMain();
            Assert.IsNotNull(mainSubFirm, "Основное подразделение не было создано");
            // Проверяем, что оно помечено как Основное
            Assert.IsTrue(mainSubFirm.IsMain());

            // Assert 2:Мы берем список имен прямо из фабрики и проверяем, что у фирмы они ест
            foreach (var fieldName in factory.FldNames)
            {
                Assert.IsTrue(firm.ExistField(fieldName), $"Поле {fieldName} не было создано!");
                Assert.AreEqual("", firm.GetField(fieldName), $"Новое поле {fieldName} должно быть пустым");
            }
            // Проверка на 5 полей
            Assert.AreEqual(5, factory.FldNames.Count);
        }

        // Переименование полей: установка, переименование, проверка.
        // После переименования старого имени в словаре нет, поэтому обращение к нему
        // выбрасывает KeyNotFoundException — тест проверяет, что эта ошибка возникает.
        [TestMethod]
        public void Test02_RenameAll5Fields_InThreeCycles()
        {
            // Arrange: создаём фирму, запоминаем старые имена полей,
            // готовим новые имена и тестовые значения
            var factory = new FirmFactory(new SbFirmType("Основное", true));
            var firm = factory.Create("ООО Тест", "Москва", DateTime.Now);

            string[] oldNames = factory.FldNames.ToArray();
            string[] newNames = { "Сайт", "ИНН", "Телефон", "Директор", "Примечание" };
            string[] testValues = { "www.site.ru", "1234567890", "+79991234567", "Иванов", "VIP" };

            // Цикл 1 — установка: записываем значения во все 5 полей под старыми именами
            for (int i = 0; i < oldNames.Length; i++)
            {
                firm.SetField(oldNames[i], testValues[i]);
            }

            // Цикл 2 — переименование: меняем имена всех 5 полей
            for (int i = 0; i < oldNames.Length; i++)
            {
                firm.RenameField(oldNames[i], newNames[i]);
            }

            // Цикл 3 — проверка: значения сохранились под новыми именами,
            // а обращение к старому имени выбрасывает KeyNotFoundException (такого ключа в словаре больше нет)
            for (int i = 0; i < oldNames.Length; i++)
            {
                Assert.AreEqual(testValues[i], firm.GetField(newNames[i]),
                    $"Значение не сохранилось при переименовании поля {oldNames[i]} в {newNames[i]}");
                Assert.ThrowsException<KeyNotFoundException>(() => firm.GetField(oldNames[i]));
            }
        }

        [TestMethod]
        public void Test03_AddNonMainSubFirm()
        {
            // Arrange: фирма из фабрики и неосновное подразделение «Отдел продаж»
            var factory = new FirmFactory(new SbFirmType("Основное", true));
            var firm = factory.Create("ООО Тест", "Москва", DateTime.Now);
            var salesType = new SbFirmType("Отдел продаж");
            var sales = new SubFirm("Отдел продаж", salesType);

            // Act: добавляем неосновное подразделение
            firm.AddSubFirm(sales);

            // Assert 1: по имени получаем тот самый отдел продаж (оригинал, а не копию)
            Assert.AreSame(sales, firm.GetSbFirm("Отдел продаж"));

            // Assert 2: по типу получаем тот самый отдел продаж (оригинал, а не копию)
            Assert.AreSame(sales, firm.GetSbFirmByType(salesType));
        }

        [TestMethod]
        public void Test04_AddContact_ToMainSubFirm()
        {
            // Arrange: Готовим фирму и тестовый контакт
            var mainType = new SbFirmType("Основное", true);
            var factory = new FirmFactory(mainType);
            var firm = factory.Create("ООО Тест", "Казань", DateTime.Now);

            var contType = new ContType("Звонок");
            var contact = new Contact(DateTime.Now, DateTime.Now.AddHours(1), "Позвонили", "Обсудили", contType);

            // Act: Добавляем контакт фирм
            firm.AddContact(contact);

            // Получаем контакт из фирмы по контакту-образцу
            var stored = firm.GetContact(contact);

            // Assert: объекты разные (фирма хранит свою копию), а суть одна
            Assert.AreNotSame(contact, stored);
            Assert.AreEqual(contact, stored);
        }

        // Получение контактов по типу у Основного подразделения одной фирмы:
        // в Основное подразделение добавлены контакты двух разных типов,
        // по каждому типу возвращается свой контакт — копия, хранимая фирмой.
        [TestMethod]
        public void Test05_GetContactsByType_FromFirm()
        {
            // Arrange: одна фирма и два контакта разных типов
            var factory = new FirmFactory(new SbFirmType("Основное", true));
            var firm = factory.Create("ООО Тест", "Москва", DateTime.Now);

            var callType = new ContType("Звонок");
            var mailType = new ContType("Email");
            var call = new Contact(new DateTime(2026, 11, 1), new DateTime(2026, 11, 1), "Звонок директору", "Знакомство", callType);
            var mail = new Contact(new DateTime(2026, 11, 3), new DateTime(2026, 11, 3), "Рассылка", "Прайс", mailType);

            // Act: добавляем оба контакта в Основное подразделение фирмы
            firm.AddContact(call);
            firm.AddContact(mail);

            // Assert 1: по первому типу («Звонок») вернулся звонок — объект другой, суть одна
            var calls = firm.GetContactsByType(callType);
            Assert.AreEqual(1, calls.Count);
            Assert.AreEqual(call, calls[0]);
            Assert.AreNotSame(call, calls[0]);

            // Assert 2: по второму типу («Email») вернулось письмо — объект другой, суть одна
            var mails = firm.GetContactsByType(mailType);
            Assert.AreEqual(1, mails.Count);
            Assert.AreEqual(mail, mails[0]);
            Assert.AreNotSame(mail, mails[0]);
        }

        // Получение контактов по типу из фирмы с двумя подразделениями:
        // контакты двух типов добавлены и в Основное, и в неосновное подразделение,
        // поэтому по каждому типу фирма возвращает два контакта — по одному из каждого подразделения.
        [TestMethod]
        public void Test06_GetContactsByType_FromTwoSubFirms()
        {
            // Arrange: фирма с Основным подразделением и неосновным «Отдел продаж»
            var factory = new FirmFactory(new SbFirmType("Основное", true));
            var firm = factory.Create("ООО Тест", "Москва", DateTime.Now);
            var salesType = new SbFirmType("Отдел продаж");
            firm.AddSubFirm(new SubFirm("Отдел продаж", salesType));

            // два контакта разных типов
            var callType = new ContType("Звонок");
            var mailType = new ContType("Email");
            var call = new Contact(new DateTime(2026, 11, 1), new DateTime(2026, 11, 1), "Звонок", "Знакомство", callType);
            var mail = new Contact(new DateTime(2026, 11, 3), new DateTime(2026, 11, 3), "Рассылка", "Прайс", mailType);

            // Act: добавляем оба контакта и в Основное, и в неосновное подразделение
            firm.AddContact(call);
            firm.AddContact(mail);
            firm.AddContToSbFirm(call, salesType);
            firm.AddContToSbFirm(mail, salesType);

            // Assert 1: по типу «Звонок» вернулись два звонка — по одному из каждого подразделения;
            // каждый сравнивается с оригиналом: суть одна, но объект другой (копия подразделения)
            var calls = firm.GetContactsByType(callType);
            Assert.AreEqual(2, calls.Count);
            Assert.AreEqual(call, calls[0]);
            Assert.AreEqual(call, calls[1]);
            Assert.AreNotSame(call, calls[0]);
            Assert.AreNotSame(call, calls[1]);

            // Assert 2: по типу «Email» — так же два письма
            var mails = firm.GetContactsByType(mailType);
            Assert.AreEqual(2, mails.Count);
            Assert.AreEqual(mail, mails[0]);
            Assert.AreEqual(mail, mails[1]);
            Assert.AreNotSame(mail, mails[0]);
            Assert.AreNotSame(mail, mails[1]);
        }

        [TestMethod]
        public void Test07_AddContact_ToMainAndNonMainSubFirm()
        {
            // Arrange: фирма с Основным и неосновным подразделением
            var mainType = new SbFirmType("Основное", true);
            var salesType = new SbFirmType("Отдел продаж");
            var factory = new FirmFactory(mainType);
            var firm = factory.Create("ООО Тест", "Москва", DateTime.Now);
            var sales = new SubFirm("Отдел продаж", salesType);
            firm.AddSubFirm(sales);

            var callType = new ContType("Звонок");
            var mainContact = new Contact(new DateTime(2026, 11, 1), new DateTime(2026, 11, 1), "Звонок директору", "Обсудили договор", callType);
            var salesContact = new Contact(new DateTime(2026, 11, 2), new DateTime(2026, 11, 2), "Звонок в продажи", "Уточнили цены", callType);

            // Act: контакт в Основное (через фирму) и в неосновное (по его типу)
            firm.AddContact(mainContact);
            firm.AddContToSbFirm(salesContact, salesType);

            // Assert: каждый контакт лежит только в своём подразделении
            Assert.IsTrue(firm.GetMain().ExistContact(mainContact));
            Assert.IsFalse(firm.GetMain().ExistContact(salesContact));

            Assert.IsTrue(sales.ExistContact(salesContact));
            Assert.IsFalse(sales.ExistContact(mainContact));

            // Фирма в целом знает об обоих контактах
            Assert.IsTrue(firm.ExistContact(mainContact));
            Assert.IsTrue(firm.ExistContact(salesContact));
        }

        [TestMethod]
        public void Test08_AddContactByType_ToTwoSubFirms()
        {
            // Arrange: два подразделения одного типа и одно другого
            var mainType = new SbFirmType("Основное", true);
            var branchType = new SbFirmType("Филиал");
            var factory = new FirmFactory(mainType);
            var firm = factory.Create("ООО Тест", "Москва", DateTime.Now);

            var branch1 = new SubFirm("Филиал Казань", branchType);
            var branch2 = new SubFirm("Филиал Самара", branchType);
            firm.AddSubFirm(branch1);
            firm.AddSubFirm(branch2);

            var contact = new Contact(new DateTime(2026, 11, 10), new DateTime(2026, 11, 10), "Рассылка", "Новый прайс", new ContType("Email"));

            // Act: добавляем контакт всем подразделениям типа "Филиал"
            int added = firm.AddContToSbFirm(contact, branchType);

            // Assert: контакт получили оба филиала, Основное подразделение не затронуто
            Assert.AreEqual(2, added);
            Assert.IsTrue(branch1.ExistContact(contact));
            Assert.IsTrue(branch2.ExistContact(contact));
            Assert.IsFalse(firm.GetMain().ExistContact(contact));

            // У каждого филиала своя копия: сравниваем с оригиналом — суть одна, объект другой
            Assert.AreNotSame(contact, branch1.GetContact(contact));
            Assert.AreNotSame(contact, branch2.GetContact(contact));
        }

        [TestMethod]
        public void Test09_CloneContact()
        {
            // Arrange: Создаем оригинальный контакт
            var contType = new ContType("Email");
            var contact = new Contact(DateTime.Now, DateTime.Now, "Текст", "Инфо", contType);

            // Act: Клонируем его
            var clone = contact.Clone();

            // Assert: Клон равен по значению, но это разные объекты в памяти
            Assert.AreEqual(contact, clone);
            Assert.AreNotSame(contact, clone);
        }

        [TestMethod]
        public void Test10_FilterByTown_And_MassUpdate()
        {
            // Arrange: Создаем 3 фирмы (две в Москве, одну в Питере) и добавляем в менеджер
            var mainType = new SbFirmType("Основное", true);
            var factory = new FirmFactory(mainType);

            var firm1 = factory.Create("Альфа", "Москва", DateTime.Now);
            var firm2 = factory.Create("Бета", "Питер", DateTime.Now);
            var firm3 = factory.Create("Гамма", "Москва", DateTime.Now);

            var manager = new FirmManager();
            manager.AddFirm(firm1);
            manager.AddFirm(firm2);
            manager.AddFirm(firm3);

            // Act: Фильтруем по Москве и массово меняем пользовательское поле "Field1"
            var moscowFirms = manager.FilterByTown("Москва");
            manager.SetFieldForFirms(moscowFirms, "Field1", "VIP");

            // Assert: В выборке 2 фирмы. У московских поле изменилось, у питерской осталось пустым
            Assert.AreEqual(2, moscowFirms.Count);
            Assert.AreEqual("VIP", firm1.GetField("Field1"));
            Assert.AreEqual("VIP", firm3.GetField("Field1"));
            Assert.AreEqual("", firm2.GetField("Field1"));
        }

        [TestMethod]
        public void Test11_FilterByContactType()
        {
            // Arrange: Создаем две фирмы и разные контакты для них
            var mainType = new SbFirmType("Основное", true);
            var factory = new FirmFactory(mainType);

            var firm1 = factory.Create("Фирма 1", "Москва", DateTime.Now);
            var firm2 = factory.Create("Фирма 2", "Москва", DateTime.Now);

            var manager = new FirmManager();
            manager.AddFirm(firm1);
            manager.AddFirm(firm2);

            var callType = new ContType("Звонок");
            var emailType = new ContType("Email");

            firm1.AddContact(new Contact(DateTime.Now, DateTime.Now, "Текст", "Инфо", callType)); // У первой звонок
            firm2.AddContact(new Contact(DateTime.Now, DateTime.Now, "Текст", "Инфо", emailType)); // У второй емейл

            // Act: Ищем фирмы, у которых есть контакт типа "Звонок"
            var firmsWithCalls = manager.FilterByContactType(callType);

            // Assert: Найдена только 1 фирма (первая)
            Assert.AreEqual(1, firmsWithCalls.Count);
            Assert.AreEqual("Фирма 1", firmsWithCalls[0].Name);
        }

        [TestMethod]
        public void Test12_SearchByContactType_InAnySubFirm()
        {
            // Arrange: три фирмы
            var mainType = new SbFirmType("Основное", true);
            var branchType = new SbFirmType("Филиал");
            var factory = new FirmFactory(mainType);
            var manager = new FirmManager();

            var firmA = factory.Create("Альфа", "Москва", DateTime.Now);
            var firmB = factory.Create("Бета", "Москва", DateTime.Now);
            var firmC = factory.Create("Гамма", "Москва", DateTime.Now);
            manager.AddFirm(firmA);
            manager.AddFirm(firmB);
            manager.AddFirm(firmC);

            var meetType = new ContType("Встреча");
            var callType = new ContType("Звонок");

            // Альфа: встреча в неосновном подразделении (филиале)
            firmA.AddSubFirm(new SubFirm("Филиал", branchType));
            firmA.AddContToSbFirm(new Contact(DateTime.Now, DateTime.Now, "Встреча", "Презентация", meetType), branchType);
            // Бета: встреча в Основном подразделении
            firmB.AddContact(new Contact(DateTime.Now, DateTime.Now, "Встреча", "Переговоры", meetType));
            // Гамма: только звонок
            firmC.AddContact(new Contact(DateTime.Now, DateTime.Now, "Звонок", "Напоминание", callType));

            // Act: ищем фирмы с контактом типа "Встреча"
            var found = manager.FilterByContactType(meetType);

            // Assert: найдены Альфа и Бета, Гамма не попала
            Assert.AreEqual(2, found.Count);
            Assert.IsTrue(found.Contains(firmA));
            Assert.IsTrue(found.Contains(firmB));
            Assert.IsFalse(found.Contains(firmC));
        }

        // Защита: второе Основное подразделение добавить нельзя.
        [TestMethod]
        public void Test13_SecondMainSubFirm_Throws()
        {
            // Arrange: у фирмы из фабрики уже есть Основное подразделение
            var mainType = new SbFirmType("Основное", true);
            var factory = new FirmFactory(mainType);
            var firm = factory.Create("ООО Тест", "Москва", DateTime.Now);
            var main = firm.GetMain();
            var secondMain = new SubFirm("Ещё одно основное", mainType);

            // Act + Assert: AddSubFirm выбрасывает InvalidOperationException
            Assert.ThrowsException<InvalidOperationException>(() => firm.AddSubFirm(secondMain));

            // После ошибки Основное подразделение осталось прежним
            Assert.AreSame(main, firm.GetMain());
        }

        // Автономность хранения: та же фирма, но пользовательские поля хранятся не в Dictionary,
        // а в Hashtable. Подменяется только реализация контейнера в фабрике — классы Firm
        // и тесты не меняются, сценарий переименования работает так же.
        private class HashFirmFactory : FirmFactory
        {
            public HashFirmFactory(SbFirmType mainType) : base(mainType)
            {
            }

            protected override IUsrFieldCol CreateUsrFieldCol()
            {
                return new HashUsrFieldCol();
            }
        }

        [TestMethod]
        public void Test14_RenameFields_WithHashtableContainer()
        {
            // Arrange: фабрика, хранящая поля в Hashtable
            var factory = new HashFirmFactory(new SbFirmType("Основное", true));
            var firm = factory.Create("ООО Тест", "Москва", DateTime.Now);

            string[] oldNames = factory.FldNames.ToArray();
            string[] newNames = { "Сайт", "ИНН", "Телефон", "Директор", "Примечание" };
            string[] testValues = { "www.site.ru", "1234567890", "+79991234567", "Иванов", "VIP" };

            // Цикл 1 — установка
            for (int i = 0; i < oldNames.Length; i++)
            {
                firm.SetField(oldNames[i], testValues[i]);
            }

            // Цикл 2 — переименование
            for (int i = 0; i < oldNames.Length; i++)
            {
                firm.RenameField(oldNames[i], newNames[i]);
            }

            // Цикл 3 — проверка: значения на месте, старые имена — KeyNotFoundException
            for (int i = 0; i < oldNames.Length; i++)
            {
                Assert.AreEqual(testValues[i], firm.GetField(newNames[i]));
                Assert.ThrowsException<KeyNotFoundException>(() => firm.GetField(oldNames[i]));
            }
        }
    }
}
