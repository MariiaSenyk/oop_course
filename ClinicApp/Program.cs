namespace ClinicApp;

using System.Globalization;
using ClinicApp.Enums;
using ClinicApp.Interfaces;
using ClinicApp.Managers;
using ClinicApp.Models;
using ClinicApp.Utils;
using ClinicApp.Comparators;
using ClinicApp.Extensions;
using System.Collections.Generic;

public static class Program
{
    public static void Main()
    {
        System.Threading.Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Clinic clinic = new Clinic("Медична Клініка");

        clinic.Patients.Add(new Patient("Іван", "Петренко", new DateTime(1985, 5, 15), BloodType.APositive, "0501234567"));
        clinic.Patients.Add(new Patient("Олена", "Коваль", new DateTime(1993, 8, 20), BloodType.BNegative, "0672345678"));
        clinic.Patients.Add(new Patient("Максим", "Бойко", new DateTime(2010, 3, 10), BloodType.OPositive, "0933456789"));
        clinic.Patients.Add(new Patient("Марія", "Ткач"));

        Doctor d1 = new Doctor("Олег", "Сидоренко", Speciality.Cardiology, "LIC-001", "0441234567");
        d1.Schedule = new WorkSchedule(8, 16);
        clinic.Doctors.Add(d1);

        Doctor d2 = new Doctor("Наталія", "Мороз", Speciality.Neurology, "LIC-002", "0442345678");
        d2.Schedule = new WorkSchedule(9, 18);
        clinic.Doctors.Add(d2);

        Doctor d3 = new Doctor("Андрій", "Власенко", Speciality.Pediatrics, "LIC-003", "0443456789");
        clinic.Doctors.Add(d3);

        clinic.Appointments.Book(1, 1, new DateTime(2027, 5, 9, 10, 0, 0));
        clinic.Appointments.BookUrgent(2, 2, new DateTime(2027, 5, 9, 11, 0, 0), "біль у грудях");
        clinic.Appointments.BookSpecialist(3, 3, new DateTime(2027, 5, 10, 9, 0, 0), "кардіологія");

        clinic.MedicalRecords.Add(new Diagnosis(1, 1, DateTime.Today.AddDays(-30), "I10", "Гіпертонічна хвороба", isChronic: true));
        clinic.MedicalRecords.Add(new Diagnosis(1, 1, DateTime.Today.AddDays(-5), "J06.9", "Гострий ринофарингіт"));
        clinic.MedicalRecords.Add(new LabResult(1, 1, DateTime.Today.AddDays(-10), "Гемоглобін", 145, "г/л", "120–160", isNormal: true));
        clinic.MedicalRecords.Add(new LabResult(1, 1, DateTime.Today.AddDays(-10), "Холестерин", 6.2, "ммоль/л", "< 5.2", isNormal: false));
        clinic.MedicalRecords.Add(new Prescription(1, 1, DateTime.Today.AddDays(-5), "Лізиноприл", "10 мг", 30, "1 раз на добу вранці"));
        clinic.MedicalRecords.Add(new Prescription(2, 2, DateTime.Today.AddDays(-40), "Аспірин", "500 мг", 10, "після їжі"));
        clinic.MedicalRecords.Add(new Diagnosis(3, 3, DateTime.Today.AddDays(-3), "J45", "Бронхіальна астма"));
        clinic.MedicalRecords.Add(new LabResult(2, 2, DateTime.Today.AddDays(-2), "Цукор", 5.4, "ммоль/л", "4.0–6.0", isNormal: true));

        Console.WriteLine();
        Console.WriteLine("== new vs override ==");

        UrgentAppointment urgent = new UrgentAppointment(1, 1, DateTime.Today.AddDays(1).AddHours(15), "тест");
        Appointment asBase = urgent;

        Console.WriteLine($"Через Appointment:       {asBase.GetDescription()} | пріоритет {asBase.GetPriority()}");
        Console.WriteLine($"Через UrgentAppointment: {urgent.GetDescription()} | пріоритет {urgent.GetPriority()}");

        Console.WriteLine();
        Console.WriteLine("== VIP discount ==");

        Appointment vipRegular = new RegularAppointment(1, 1, DateTime.Today.AddDays(2).AddHours(10), 30);
        vipRegular.DiscountMultiplier = 0.8m;
        Console.WriteLine($"VIP Regular: {vipRegular.GetCost():F2} грн");

        Appointment vipUrgent = new UrgentAppointment(1, 1, DateTime.Today.AddDays(2).AddHours(11), "тест", 30);
        vipUrgent.DiscountMultiplier = 0.8m;
        Console.WriteLine($"VIP Urgent: {vipUrgent.GetCost():F2} грн");

        Appointment vipSpecialist = new SpecialistAppointment(1, 1, DateTime.Today.AddDays(2).AddHours(12), "тест", 30);
        vipSpecialist.DiscountMultiplier = 0.8m;
        Console.WriteLine($"VIP Specialist: {vipSpecialist.GetCost():F2} грн");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("╔══════════════════════════════════════════════╗");
            Console.WriteLine("║           МЕДИЧНА КЛІНІКА                    ║");
            Console.WriteLine("╠══════════════════════════════════════════════╣");
            Console.WriteLine("║  1. Пацієнти       — реєстрація, пошук       ║");
            Console.WriteLine("║  2. Лікарі         — персонал, розклад       ║");
            Console.WriteLine("║  3. Записи         — прийоми, скасування     ║");
            Console.WriteLine("║  4. Медична картка — діагнози, рецепти       ║");
            Console.WriteLine("║  5. Рахунки        — оплата, борги           ║");
            Console.WriteLine("║  6. Черга          — очікування, прийом      ║");
            Console.WriteLine("║  7. Звіт           — загальна статистика     ║");
            Console.WriteLine("║  8. Аналітика      — рейтинги та лідери      ║");
            Console.WriteLine("║  9. Плани лікування — рефлексія, атрибути    ║");
            Console.WriteLine("║ 10. Файли          — лог, експорт, імпорт    ║");
            Console.WriteLine("║ 11. Звіти          — LINQ-звіти              ║");
            Console.WriteLine("║ 12. Фільтри        — Func, Action, Pipeline  ║");
            Console.WriteLine("║  0. Вийти                                    ║");
            Console.WriteLine("╚══════════════════════════════════════════════╝");
            Console.Write("Оберіть розділ: ");

            string choice = Console.ReadLine()!;

            if (choice == "1") PatientMenu(clinic);
            else if (choice == "2") DoctorMenu(clinic);
            else if (choice == "3") AppointmentMenu(clinic);
            else if (choice == "4") MedicalRecordsMenu(clinic);
            else if (choice == "5") BillingMenu(clinic);
            else if (choice == "6") WaitingRoomMenu(clinic);
            else if (choice == "7") clinic.GenerateReport();
            else if (choice == "8") AnalyticsMenu(clinic);
            else if (choice == "9") TreatmentPlansMenu(clinic);
            else if (choice == "10") FilesMenu(clinic);
            else if (choice == "11") ReportsMenu(clinic);
            else if (choice == "12") FunctionalMenu(clinic);
            else if (choice == "0")
            {
                clinic.Tracker.PrintSummary();
                clinic.Tracker.SaveSummary();

                Console.Write("Зберегти сесію? (y/n): ");
                string saveAnswer = Console.ReadLine()!;
                if (saveAnswer.Trim().ToLower() == "y")
                {
                    clinic.Session.Save(clinic);
                    Console.WriteLine("Сесію збережено.");
                }
                Console.WriteLine("До побачення.");
                clinic.Logger.LogInfo("Система завершила роботу.");
                break;
            }
            else Console.WriteLine("Невідома команда.");
        }
    }

    private static void PatientMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Меню: Пацієнти ===");
            Console.WriteLine("1. Показати всіх");
            Console.WriteLine("2. Додати пацієнта");
            Console.WriteLine("3. Знайти за ім'ям");
            Console.WriteLine("4. Видалити за Id");
            Console.WriteLine("5. Статистика");
            Console.WriteLine("0. Назад");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine()!;

            if (choice == "1") clinic.Patients.DisplayAll();
            else if (choice == "2")
            {
                try
                {
                    Console.Write("Ім'я: "); string firstName = Console.ReadLine()!;
                    Console.Write("Прізвище: "); string lastName = Console.ReadLine()!;
                    Console.Write("Рік народження: "); int year = int.Parse(Console.ReadLine()!);
                    Console.Write("Місяць народження: "); int month = int.Parse(Console.ReadLine()!);
                    Console.Write("День народження: "); int day = int.Parse(Console.ReadLine()!);
                    Console.Write("Група крові (0-Unknown, 1-APositive, 2-ANegative, 3-BPositive, 4-BNegative, 5-ABPositive, 6-ABNegative, 7-OPositive, 8-ONegative): ");
                    int bloodChoice = int.Parse(Console.ReadLine()!);
                    BloodType bloodType = (BloodType)bloodChoice;
                    Console.Write("Телефон: "); string phone = Console.ReadLine()!;
                    Patient newPatient = new Patient(firstName, lastName, new DateTime(year, month, day), bloodType, phone);
                    clinic.Patients.Add(newPatient);
                }
                catch (ArgumentOutOfRangeException e) { Console.WriteLine("Помилка: " + e.Message); }
                catch (ArgumentException e) { Console.WriteLine("Помилка: " + e.Message); }
            }
            else if (choice == "3")
            {
                Console.Write("Пошук: "); string query = Console.ReadLine()!;
                Patient[] found = clinic.Patients.FindByName(query);
                if (found.Length == 0) Console.WriteLine("Нічого не знайдено.");
                else
                {
                    Console.WriteLine($"Знайдено: {found.Length}");
                    for (int i = 0; i < found.Length; i++) Console.WriteLine(found[i]);
                }
            }
            else if (choice == "4")
            {
                if (!TryReadInt("Id пацієнта для видалення: ", out int id)) continue;
                bool removed = clinic.Patients.Remove(id);
                Console.WriteLine(removed ? $"Пацієнта [{id}] видалено." : $"Пацієнта з Id={id} не знайдено.");
            }
            else if (choice == "5") clinic.Patients.DisplayStats();
            else if (choice == "0") break;
            else Console.WriteLine("Невідома команда.");
        }
    }

    private static void DoctorMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Меню: Лікарі ===");
            Console.WriteLine("1. Показати всіх");
            Console.WriteLine("2. Додати лікаря");
            Console.WriteLine("3. Знайти за спеціальністю");
            Console.WriteLine("4. Видалити за Id");
            Console.WriteLine("5. Вільні години лікаря");
            Console.WriteLine("6. Статистика");
            Console.WriteLine("0. Назад");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine()!;

            if (choice == "1") clinic.Doctors.DisplayAll();
            else if (choice == "2")
            {
                try
                {
                    Console.Write("Ім'я: "); string firstName = Console.ReadLine()!;
                    Console.Write("Прізвище: "); string lastName = Console.ReadLine()!;
                    Console.Write("Спеціальність (General, Cardiology, Neurology, Pediatrics, Surgery, Orthopedics, Dermatology, Emergency): ");
                    string specialityText = Console.ReadLine()!;
                    Speciality speciality = (Speciality)Enum.Parse(typeof(Speciality), specialityText, true);
                    Console.Write("Номер ліцензії: "); string license = Console.ReadLine()!;
                    Console.Write("Телефон: "); string phone = Console.ReadLine()!;
                    Console.Write("Година початку роботи: "); int start = int.Parse(Console.ReadLine()!);
                    Console.Write("Година кінця роботи: "); int end = int.Parse(Console.ReadLine()!);
                    Doctor newDoctor = new Doctor(firstName, lastName, speciality, license, phone);
                    newDoctor.Schedule = new WorkSchedule(start, end);
                    clinic.Doctors.Add(newDoctor);
                }
                catch (ArgumentOutOfRangeException e) { Console.WriteLine("Помилка: " + e.Message); }
                catch (ArgumentException e) { Console.WriteLine("Помилка: " + e.Message); }
            }
            else if (choice == "3")
            {
                Console.Write("Спеціальність: "); string query = Console.ReadLine()!;
                Doctor[] found = clinic.Doctors.FindBySpeciality(query);
                if (found.Length == 0) Console.WriteLine("Нічого не знайдено.");
                else
                {
                    Console.WriteLine($"Знайдено: {found.Length}");
                    for (int i = 0; i < found.Length; i++) Console.WriteLine(found[i]);
                }
            }
            else if (choice == "4")
            {
                if (!TryReadInt("Id лікаря для видалення: ", out int id)) continue;
                bool removed = clinic.Doctors.Remove(id);
                Console.WriteLine(removed ? $"Лікаря [{id}] видалено." : $"Лікаря з Id={id} не знайдено.");
            }
            else if (choice == "5")
            {
                if (!TryReadInt("ID лікаря: ", out int doctorId)) continue;
                Doctor? doctor = clinic.Doctors.FindById(doctorId);
                if (doctor == null) { Console.WriteLine("Лікаря не знайдено."); continue; }
                ISchedulable schedulable = doctor;
                Console.Write("Дата (dd.MM.yyyy): "); string dateText = Console.ReadLine()!;
                if (!DateTime.TryParseExact(dateText, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                { Console.WriteLine("Некоректна дата."); continue; }
                if (!TryReadInt("Скільки слотів: ", out int slotCount)) continue;
                try
                {
                    DateTime[] slots = schedulable.GetAvailableSlots(date, slotCount);
                    for (int i = 0; i < slots.Length; i++) Console.WriteLine(slots[i].ToString("HH:mm"));
                }
                catch (ArgumentOutOfRangeException e) { Console.WriteLine("Помилка: " + e.Message); }
            }
            else if (choice == "6") clinic.Doctors.DisplayStats();
            else if (choice == "0") break;
            else Console.WriteLine("Невідома команда.");
        }
    }

    private static void AppointmentMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Меню: Записи ===");
            Console.WriteLine("1. Показати всі майбутні");
            Console.WriteLine("2. Створити запис");
            Console.WriteLine("3. Скасувати запис");
            Console.WriteLine("4. Завершити запис");
            Console.WriteLine("5. Записи пацієнта");
            Console.WriteLine("6. Записи лікаря");
            Console.WriteLine("7. Записи на дату");
            Console.WriteLine("8. Скасувати всі записи пацієнта");
            Console.WriteLine("9. За типом прийому");
            Console.WriteLine("0. Назад");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine()!;

            if (choice == "1") clinic.Appointments.DisplayList(clinic.Appointments.GetUpcoming());
            else if (choice == "2")
            {
                try
                {
                    Console.WriteLine("Доступні пацієнти:"); clinic.Patients.DisplayAll();
                    Console.WriteLine("Доступні лікарі:"); clinic.Doctors.DisplayAll();
                    if (!TryReadInt("Id пацієнта: ", out int patientId)) continue;
                    if (!TryReadInt("Id лікаря: ", out int doctorId)) continue;
                    Console.Write("Рік: "); int year = int.Parse(Console.ReadLine()!);
                    Console.Write("Місяць: "); int month = int.Parse(Console.ReadLine()!);
                    Console.Write("День: "); int day = int.Parse(Console.ReadLine()!);
                    Console.Write("Година: "); int hour = int.Parse(Console.ReadLine()!);
                    Console.Write("Хвилини: "); int minute = int.Parse(Console.ReadLine()!);
                    Console.Write("Тривалість (хвилин): "); int duration = int.Parse(Console.ReadLine()!);
                    clinic.Appointments.Book(patientId, doctorId, new DateTime(year, month, day, hour, minute, 0), duration);
                }
                catch (ArgumentOutOfRangeException e) { Console.WriteLine("Помилка: " + e.Message); }
                catch (ArgumentException e) { Console.WriteLine("Помилка: " + e.Message); }
            }
            else if (choice == "3")
            {
                if (!TryReadInt("Id запису: ", out int id)) continue;
                Console.Write("Причина: "); string reason = Console.ReadLine()!;
                bool ok = clinic.Appointments.Cancel(id, reason);
                Console.WriteLine(ok ? $"Запис [{id}] скасовано." : $"Не вдалося скасувати запис [{id}].");
            }
            else if (choice == "4")
            {
                if (!TryReadInt("Id запису: ", out int id)) continue;
                bool ok = clinic.Appointments.Complete(id);
                Console.WriteLine(ok ? $"Запис [{id}] завершено." : $"Не вдалося завершити запис [{id}].");
            }
            else if (choice == "5")
            {
                if (!TryReadInt("Id пацієнта: ", out int patientId)) continue;
                clinic.Appointments.DisplayList(clinic.Appointments.GetByPatient(patientId));
            }
            else if (choice == "6")
            {
                if (!TryReadInt("Id лікаря: ", out int doctorId)) continue;
                clinic.Appointments.DisplayList(clinic.Appointments.GetByDoctor(doctorId));
            }
            else if (choice == "7")
            {
                Console.Write("Рік: "); int year = int.Parse(Console.ReadLine()!);
                Console.Write("Місяць: "); int month = int.Parse(Console.ReadLine()!);
                Console.Write("День: "); int day = int.Parse(Console.ReadLine()!);
                clinic.Appointments.DisplayList(clinic.Appointments.GetByDate(year, month, day));
            }
            else if (choice == "8")
            {
                if (!TryReadInt("ID пацієнта: ", out int patientId)) continue;
                Console.Write("Причина (Enter — без причини): "); string reason = Console.ReadLine()!;
                Appointment[] items = clinic.Appointments.GetByPatient(patientId);
                int cancelled = clinic.Appointments.CancelAll(items, reason);
                Console.WriteLine($"Скасовано записів: {cancelled}");
            }
            else if (choice == "9")
            {
                Console.WriteLine("  1. Термінові"); Console.WriteLine("  2. Консультації спеціаліста"); Console.WriteLine("  3. Звичайні");
                Console.Write("Оберіть: "); string typeChoice = Console.ReadLine()!;
                if (typeChoice == "1") clinic.Appointments.DisplayList(clinic.Appointments.GetUrgent());
                else if (typeChoice == "2") clinic.Appointments.DisplayList(clinic.Appointments.GetSpecialist());
                else if (typeChoice == "3") clinic.Appointments.DisplayList(clinic.Appointments.GetRegular());
                else Console.WriteLine("Невідома команда.");
            }
            else if (choice == "0") break;
            else Console.WriteLine("Невідома команда.");
        }
    }

    private static void MedicalRecordsMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Меню: Медична картка ===");
            Console.WriteLine("1. Картка пацієнта (зведення)");
            Console.WriteLine("2. Усі записи пацієнта");
            Console.WriteLine("3. Додати діагноз");
            Console.WriteLine("4. Додати аналіз");
            Console.WriteLine("5. Додати рецепт");
            Console.WriteLine("6. Записи лікаря");
            Console.WriteLine("0. Назад");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine()!;

            if (choice == "1")
            {
                if (!TryReadInt("ID пацієнта: ", out int patientId)) continue;
                clinic.MedicalRecords.DisplayPatientSummary(patientId);
            }
            else if (choice == "2")
            {
                if (!TryReadInt("ID пацієнта: ", out int patientId)) continue;
                MedicalRecord[] records = clinic.MedicalRecords.GetByPatient(patientId);
                if (records.Length == 0) Console.WriteLine("Записів не знайдено.");
                else
                {
                    for (int i = 0; i < records.Length; i++) Console.WriteLine($"{records[i].GetRecordType()}: {records[i].GetSummary()}");
                }
            }
            else if (choice == "3")
            {
                try
                {
                    Console.WriteLine("Доступні пацієнти:"); clinic.Patients.DisplayAll();
                    Console.WriteLine("Доступні лікарі:"); clinic.Doctors.DisplayAll();
                    if (!TryReadInt("ID пацієнта: ", out int patientId)) continue;
                    if (!TryReadInt("ID лікаря: ", out int doctorId)) continue;
                    if (clinic.Patients.FindById(patientId) == null) { Console.WriteLine($"Пацієнта з ID {patientId} не знайдено."); continue; }
                    if (clinic.Doctors.FindById(doctorId) == null) { Console.WriteLine($"Лікаря з ID {doctorId} не знайдено."); continue; }
                    Console.Write("Код діагнозу (напр. J06.9): "); string code = Console.ReadLine()!;
                    Console.Write("Опис: "); string description = Console.ReadLine()!;
                    Console.Write("Хронічне? (1=так, 0=ні): "); int chronicChoice = int.Parse(Console.ReadLine()!);
                    bool isChronic = chronicChoice == 1;
                    Diagnosis newDiagnosis = new Diagnosis(patientId, doctorId, DateTime.Today, code, description, isChronic);
                    clinic.MedicalRecords.Add(newDiagnosis);
                }
                catch (ArgumentOutOfRangeException e) { Console.WriteLine("Помилка: " + e.Message); }
                catch (ArgumentException e) { Console.WriteLine("Помилка: " + e.Message); }
            }
            else if (choice == "4")
            {
                try
                {
                    Console.WriteLine("Доступні пацієнти:"); clinic.Patients.DisplayAll();
                    Console.WriteLine("Доступні лікарі:"); clinic.Doctors.DisplayAll();
                    if (!TryReadInt("ID пацієнта: ", out int patientId)) continue;
                    if (!TryReadInt("ID лікаря: ", out int doctorId)) continue;
                    if (clinic.Patients.FindById(patientId) == null) { Console.WriteLine($"Пацієнта з ID {patientId} не знайдено."); continue; }
                    if (clinic.Doctors.FindById(doctorId) == null) { Console.WriteLine($"Лікаря з ID {doctorId} не знайдено."); continue; }
                    Console.Write("Назва аналізу: "); string testName = Console.ReadLine()!;
                    Console.Write("Значення (число): "); string valueText = Console.ReadLine()!;
                    if (!double.TryParse(valueText, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)) { Console.WriteLine("Некоректне число."); continue; }
                    Console.Write("Одиниці виміру: "); string unit = Console.ReadLine()!;
                    Console.Write("Норма (напр. 4.0–9.0): "); string referenceRange = Console.ReadLine()!;
                    Console.Write("В нормі? (1=так, 0=ні): "); int normalChoice = int.Parse(Console.ReadLine()!);
                    bool isNormal = normalChoice == 1;
                    LabResult newLabResult = new LabResult(patientId, doctorId, DateTime.Today, testName, value, unit, referenceRange, isNormal);
                    clinic.MedicalRecords.Add(newLabResult);
                }
                catch (ArgumentOutOfRangeException e) { Console.WriteLine("Помилка: " + e.Message); }
                catch (ArgumentException e) { Console.WriteLine("Помилка: " + e.Message); }
            }
            else if (choice == "5")
            {
                try
                {
                    Console.WriteLine("Доступні пацієнти:"); clinic.Patients.DisplayAll();
                    Console.WriteLine("Доступні лікарі:"); clinic.Doctors.DisplayAll();
                    if (!TryReadInt("ID пацієнта: ", out int patientId)) continue;
                    if (!TryReadInt("ID лікаря: ", out int doctorId)) continue;
                    if (clinic.Patients.FindById(patientId) == null) { Console.WriteLine($"Пацієнта з ID {patientId} не знайдено."); continue; }
                    if (clinic.Doctors.FindById(doctorId) == null) { Console.WriteLine($"Лікаря з ID {doctorId} не знайдено."); continue; }
                    Console.Write("Препарат: "); string medication = Console.ReadLine()!;
                    Console.Write("Дозування (10 мг): "); string dosage = Console.ReadLine()!;
                    Console.Write("Кількість днів: "); string daysText = Console.ReadLine()!;
                    if (!int.TryParse(daysText, out int days)) { Console.WriteLine("Некоректне число."); continue; }
                    Console.Write("Інструкція (Enter — пропустити): "); string instructions = Console.ReadLine()!;
                    Prescription newPrescription = new Prescription(patientId, doctorId, DateTime.Today, medication, dosage, days, instructions);
                    clinic.MedicalRecords.Add(newPrescription);
                }
                catch (ArgumentOutOfRangeException e) { Console.WriteLine("Помилка: " + e.Message); }
                catch (ArgumentException e) { Console.WriteLine("Помилка: " + e.Message); }
            }
            else if (choice == "6")
            {
                if (!TryReadInt("ID лікаря: ", out int doctorId)) continue;
                MedicalRecord[] records = clinic.MedicalRecords.GetByDoctor(doctorId);
                clinic.MedicalRecords.DisplayList(records);
            }
            else if (choice == "0") break;
            else Console.WriteLine("Невідома команда.");
        }
    }

    private static void BillingMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("── Рахунки ───────────────────");
            Console.WriteLine("  1. Борги пацієнта");
            Console.WriteLine("  2. Всі неоплачені записи");
            Console.WriteLine("  3. Оплатити запис");
            Console.WriteLine("  4. Загальний борг клініки");
            Console.WriteLine("  0. Назад");
            Console.Write("Оберіть: ");

            string choice = Console.ReadLine()!;

            if (choice == "1")
            {
                if (!TryReadInt("ID пацієнта: ", out int patientId)) continue;
                IPayable[] unpaid = clinic.Billing.GetUnpaidByPatient(patientId);
                Console.WriteLine($"Неоплачені записи пацієнта #{patientId}:");
                clinic.Billing.DisplayUnpaid(unpaid);
                Console.WriteLine($"Борг: {clinic.Billing.GetPatientDebt(patientId):F2} грн");
            }
            else if (choice == "2")
            {
                IPayable[] unpaid = clinic.Billing.GetAllUnpaid();
                clinic.Billing.DisplayUnpaid(unpaid);
            }
            else if (choice == "3")
            {
                if (!TryReadInt("ID запису для оплати: ", out int id)) continue;
                bool ok = clinic.Billing.PayAppointment(id);
                Console.WriteLine(ok ? $"Запис [{id}] оплачено." : "Не вдалося оплатити: запис не знайдено, вже оплачено або скасовано.");
            }
            else if (choice == "4") Console.WriteLine($"Загальний борг по клініці: {clinic.Billing.GetTotalDebt():F2} грн");
            else if (choice == "0") break;
            else Console.WriteLine("Невідома команда.");
        }
    }

    private static void WaitingRoomMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("── Черга ───────────────────────");
            Console.WriteLine("  1. Додати пацієнта до черги");
            Console.WriteLine("  2. Прийняти першого");
            Console.WriteLine("  3. Хто перший?");
            Console.WriteLine("  4. Переглянути всю чергу");
            Console.WriteLine("  0. Назад");
            Console.Write("Оберіть: ");

            string choice = Console.ReadLine()!;

            if (choice == "1")
            {
                if (!TryReadInt("ID пацієнта: ", out int patientId)) continue;
                Patient? found = clinic.Patients.FindById(patientId);
                if (found == null) { Console.WriteLine("Пацієнта не знайдено."); continue; }
                clinic.WaitingRoom.Enqueue(found);
                Console.WriteLine($"Пацієнта {found.FullName} додано до черги.");
            }
            else if (choice == "2")
            {
                try
                {
                    Patient first = clinic.WaitingRoom.Dequeue();
                    Console.WriteLine($"Прийнято: {first.FullName}. У черзі лишилось: {clinic.WaitingRoom.Count}");
                }
                catch (InvalidOperationException e) { Console.WriteLine("Помилка: " + e.Message); }
            }
            else if (choice == "3")
            {
                try
                {
                    Patient first = clinic.WaitingRoom.Peek();
                    Console.WriteLine($"Перший у черзі: {first.FullName}");
                }
                catch (InvalidOperationException e) { Console.WriteLine("Помилка: " + e.Message); }
            }
            else if (choice == "4")
            {
                Patient[] queue = clinic.WaitingRoom.ToArray();
                if (queue.Length == 0) Console.WriteLine("Черга порожня.");
                else
                {
                    Console.WriteLine($"=== Черга ({queue.Length}) ===");
                    for (int i = 0; i < queue.Length; i++) Console.WriteLine($"{i + 1}. {queue[i].FullName}");
                }
            }
            else if (choice == "0") break;
            else Console.WriteLine("Невідома команда.");
        }
    }

    private static void AnalyticsMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("── Аналітика ───────────────────");
            Console.WriteLine("  1. Лікарі за навантаженням");
            Console.WriteLine("  2. Лікарі за виручкою");
            Console.WriteLine("  3. Лікарі за іменем");
            Console.WriteLine("  4. Пацієнти за кількістю візитів");
            Console.WriteLine("  5. Пацієнти за витратами");
            Console.WriteLine("  0. Назад");
            Console.Write("Оберіть: ");

            string choice = Console.ReadLine()!;

            if (choice == "1")
            {
                List<DoctorStats> list = CollectDoctorStats(clinic);
                list.Sort();
                foreach (var s in list) Console.WriteLine(s);
            }
            else if (choice == "2")
            {
                List<DoctorStats> list = CollectDoctorStats(clinic);
                list.Sort(new DoctorStatsByRevenue());
                foreach (var s in list) Console.WriteLine(s);
            }
            else if (choice == "3")
            {
                List<DoctorStats> list = CollectDoctorStats(clinic);
                list.Sort(new DoctorStatsByName());
                foreach (var s in list) Console.WriteLine(s);
            }
            else if (choice == "4")
            {
                List<PatientStats> list = CollectPatientStats(clinic);
                list.Sort();
                foreach (var s in list) Console.WriteLine(s);
            }
            else if (choice == "5")
            {
                List<PatientStats> list = CollectPatientStats(clinic);
                list.Sort(new PatientStatsBySpent());
                foreach (var s in list) Console.WriteLine(s);
            }
            else if (choice == "0") break;
            else Console.WriteLine("Невідома команда.");
        }
    }

    private static List<DoctorStats> CollectDoctorStats(Clinic clinic)
    {
        List<DoctorStats> list = new List<DoctorStats>();
        foreach (DoctorStats stats in clinic.Analytics.ComputeDoctorStats()) list.Add(stats);
        return list;
    }

    private static List<PatientStats> CollectPatientStats(Clinic clinic)
    {
        List<PatientStats> list = new List<PatientStats>();
        foreach (PatientStats stats in clinic.Analytics.ComputePatientStats()) list.Add(stats);
        return list;
    }

    private static void TreatmentPlansMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("── Плани лікування ────────────────────");
            Console.WriteLine("  1. Показати всі плани");
            Console.WriteLine("  2. Додати план лікування");
            Console.WriteLine("  3. Плани пацієнта");
            Console.WriteLine("  4. Активувати план");
            Console.WriteLine("  5. Завершити план");
            Console.WriteLine("  6. Скасувати план");
            Console.WriteLine("  7. Інформація про тип TreatmentPlan");
            Console.WriteLine("  0. Назад");
            Console.Write("Оберіть: ");

            string choice = Console.ReadLine()!;

            if (choice == "1")
            {
                TreatmentPlan[] plans = clinic.TreatmentPlans.GetAll();
                if (plans.Length == 0) Console.WriteLine("Список планів порожній.");
                else for (int i = 0; i < plans.Length; i++) Console.WriteLine(plans[i]);
            }
            else if (choice == "2")
            {
                Console.WriteLine("Заповніть форму:");
                TreatmentPlan plan = FormBuilder.Build<TreatmentPlan>();
                clinic.TreatmentPlans.Add(plan);
            }
            else if (choice == "3")
            {
                if (!TryReadInt("ID пацієнта: ", out int patientId)) continue;
                TreatmentPlan[] plans = clinic.TreatmentPlans.GetByPatient(patientId);
                if (plans.Length == 0) Console.WriteLine("Планів не знайдено.");
                else for (int i = 0; i < plans.Length; i++) Console.WriteLine(plans[i]);
            }
            else if (choice == "4")
            {
                if (!TryReadInt("ID плану: ", out int id)) continue;
                TreatmentPlan? plan = clinic.TreatmentPlans.GetById(id);
                if (plan == null) { Console.WriteLine("План не знайдено."); continue; }
                if (plan.Activate()) Console.WriteLine($"План [{id}] активовано.");
                else Console.WriteLine($"Неможливо активувати план [{id}] у стані {plan.Status}.");
            }
            else if (choice == "5")
            {
                if (!TryReadInt("ID плану: ", out int id)) continue;
                if (clinic.TreatmentPlans.Complete(id)) Console.WriteLine($"План [{id}] завершено.");
                else Console.WriteLine($"Неможливо завершити план [{id}].");
            }
            else if (choice == "6")
            {
                if (!TryReadInt("ID плану: ", out int id)) continue;
                TreatmentPlan? plan = clinic.TreatmentPlans.GetById(id);
                if (plan == null) { Console.WriteLine("План не знайдено."); continue; }
                if (plan.Cancel()) Console.WriteLine($"План [{id}] скасовано.");
                else Console.WriteLine($"Неможливо скасувати план [{id}] у стані {plan.Status}.");
            }
            else if (choice == "7") ModelValidator.PrintInfo(typeof(TreatmentPlan));
            else if (choice == "0") break;
            else Console.WriteLine("Невідома команда.");
        }
    }

    private static void FilesMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("── Файли ───────────────────");
            Console.WriteLine("  1. Останні рядки лога");
            Console.WriteLine("  2. Очистити лог");
            Console.WriteLine("  3. Експортувати всі звіти");
            Console.WriteLine("  4. Імпорт пацієнтів з CSV");
            Console.WriteLine("  0. Назад");
            Console.Write("Оберіть: ");

            string choice = Console.ReadLine()!;

            if (choice == "1")
            {
                if (!TryReadInt("Скільки рядків: ", out int n)) continue;
                string[] lines = clinic.Logger.GetLastLines(n);
                if (lines.Length == 0) Console.WriteLine("Лог порожній або файл не існує.");
                else foreach (var line in lines) Console.WriteLine(line);
            }
            else if (choice == "2")
            {
                clinic.Logger.Clear();
                Console.WriteLine("Лог очищено.");
            }
            else if (choice == "3")
            {
                string[] paths = clinic.Exporter.ExportAll();
                Console.WriteLine("Звіти збережено:");
                foreach (var path in paths) Console.WriteLine($"  {path}");
            }
            else if (choice == "4")
            {
                Console.Write("Шлях до файлу CSV: "); string filePath = Console.ReadLine()!;
                ImportResult res = CsvImporter.ImportPatients(clinic, filePath);
                res.Print();
            }
            else if (choice == "0") break;
            else Console.WriteLine("Невідома команда.");
        }
    }

    private static void ReportsMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("── Звіти ───────────────────────");
            Console.WriteLine("  1. Спеціальності");
            Console.WriteLine("  2. Найзавантаженіший лікар");
            Console.WriteLine("  3. Пацієнти з кількома візитами");
            Console.WriteLine("  4. Топ-3 лікарів за виручкою");
            Console.WriteLine("  5. Чи є термінові записи");
            Console.WriteLine("  6. Активні спеціальності");
            Console.WriteLine("  7. Виручка по місяцях");
            Console.WriteLine("  0. Назад");
            Console.Write("Оберіть: ");

            string choice = Console.ReadLine()!;

            if (choice == "1")
            {
                IEnumerable<SpecialityReport> stats = clinic.Reports.GetSpecialityStats();
                foreach (var s in stats) Console.WriteLine(s);
            }
            else if (choice == "2")
            {
                string? name = clinic.Reports.FindBusiestDoctorName();
                Console.WriteLine(name == null ? "Немає лікарів." : $"Найзавантаженіший лікар: {name}");
            }
            else if (choice == "3")
            {
                if (!TryReadInt("Мінімальна кількість візитів: ", out int minVisits)) continue;
                IEnumerable<string> names = clinic.Reports.GetPatientsWithMultipleVisits(minVisits);
                bool any = false;
                foreach (var name in names) { Console.WriteLine($"  {name}"); any = true; }
                if (!any) Console.WriteLine("Не знайдено пацієнтів.");
            }
            else if (choice == "4")
            {
                IEnumerable<DoctorStats> top = clinic.Reports.GetTopEarners(3);
                int i = 1;
                foreach (var s in top) { Console.WriteLine($"  {i}. {s.FullName} — {s.TotalRevenue:F2} грн"); i++; }
            }
            else if (choice == "5") Console.WriteLine(clinic.Reports.HasAnyUrgentAppointments() ? "Так" : "Ні");
            else if (choice == "6")
            {
                IEnumerable<Speciality> active = clinic.Reports.GetActiveSpecialities();
                foreach (var s in active) Console.WriteLine($"  {ClinicFormatter.FormatSpeciality(s)}");
            }
            else if (choice == "7")
            {
                IEnumerable<(int Year, int Month, decimal Total)> monthly = clinic.Reports.GetMonthlyRevenue();
                foreach (var m in monthly) Console.WriteLine($"  {m.Year}/{m.Month:D2} — {m.Total:F2} грн");
            }
            else if (choice == "0") break;
            else Console.WriteLine("Невідома команда.");
        }
    }

    private static void FunctionalMenu(Clinic clinic)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("── Фільтри ─────────────────────");
            Console.WriteLine("  1. Неоплачені прийоми і їх сума");
            Console.WriteLine("  2. Майбутні записи дорожчі за N грн");
            Console.WriteLine("  3. Повнолітні пацієнти");
            Console.WriteLine("  4. Лікарі з хоч одним записом");
            Console.WriteLine("  5. Термінові і майбутні (Filter)");
            Console.WriteLine("  6. Термінові або прострочені (Filter)");
            Console.WriteLine("  7. Дві дії над кожним записом (Processor)");
            Console.WriteLine("  8. Повний пайплайн (Pipeline)");
            Console.WriteLine("  0. Назад");
            Console.Write("Оберіть: ");

            string choice = Console.ReadLine()!;

            if (choice == "1")
            {
                var unpaid = clinic.Appointments.GetAll().Unpaid();
                decimal total = unpaid.TotalCost();
                foreach (var a in unpaid) Console.WriteLine(a);
                Console.WriteLine($"Загальна сума: {total:F2} грн");
            }
            else if (choice == "2")
            {
                if (!TryReadInt("Поріг, грн: ", out int n)) continue;
                var upcoming = clinic.Appointments.GetAll().Upcoming().CostAbove(n);
                foreach (var a in upcoming) Console.WriteLine(a);
            }
            else if (choice == "3")
            {
                var adults = clinic.Patients.GetAll().Adults();
                foreach (var p in adults) Console.WriteLine(p.FullName);
            }
            else if (choice == "4")
            {
                var busyDocs = clinic.Doctors.GetAll().WithAppointments(clinic.Appointments.GetAll());
                foreach (var d in busyDocs) Console.WriteLine(d.FullName);
            }
            else if (choice == "5")
            {
                var filter = new AppointmentFilter();
                var result = filter.Add(a => a is UrgentAppointment).And(a => a.IsUpcoming).Apply(clinic.Appointments.GetAll());
                foreach (var a in result) Console.WriteLine(a);
            }
            else if (choice == "6")
            {
                var filter = new AppointmentFilter();
                var result = filter.Add(a => a is UrgentAppointment).Or(a => a.ScheduledAt < DateTime.Now && !a.IsCancelled && !a.IsPaid).Apply(clinic.Appointments.GetAll());
                foreach (var a in result) Console.WriteLine(a);
            }
            else if (choice == "7")
            {
                var processor = new AppointmentProcessor();
                processor.Combine(
                    a => Console.WriteLine($"[PROCESS] {a}"),
                    a => clinic.Logger.LogInfo($"Оброблено запис #{a.Id}")
                );
                processor.Execute(clinic.Appointments.GetAll());
                Console.WriteLine("Дії виконано. Перевірте лог.");
            }
            else if (choice == "8")
            {
                clinic.Pipeline.Reset();
                int count = clinic.Pipeline
                    .Filter(a => !a.IsPaid)
                    .Filter(a => a.IsUpcoming)
                    .Then(a => Console.WriteLine(a))
                    .Execute(clinic.Appointments.GetAll());
                Console.WriteLine($"Оброблено: {count} записів.");
            }
            else if (choice == "0") break;
            else Console.WriteLine("Невідома команда.");
        }
    }

    private static bool TryReadInt(string prompt, out int value)
    {
        Console.Write(prompt);
        string input = Console.ReadLine()!;
        if (!int.TryParse(input, out value))
        {
            Console.WriteLine("Некоректне число.");
            return false;
        }
        return true;
    }
}