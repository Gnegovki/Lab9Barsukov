using System.Numerics;

namespace BarsukovLab9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hospital hospital = new Hospital(1, "Городская больница 1", "ул. Свердлова, 24");

            Doctor doctor1 = new Doctor(101, "Иван", "Абвгдев", "Кардиолог");
            Doctor doctor2 = new Doctor(102, "Марас", "Шакур", "Хирург");
            Doctor doctor3 = new Doctor(103, "Вова", "Адидас", "Терапевт");

            Patient patient1 = new Patient(1001, "Генерал", "Генералович", new DateTime(1980, 5, 15), "Отказ почек");
            Patient patient2 = new Patient(1002, "Олег", "Такойто", new DateTime(1995, 8, 22), "Гастрит");

            doctor1.AddPatient(patient1);
            doctor2.AddPatient(patient2);

            Cardiology cardiology = new Cardiology(201, "Кардиологическое отделение", doctor1);
            cardiology.AddDoctor(doctor1);
            cardiology.Beds = new bool[] { true, true, false, true, false };

            Surgery surgery = new Surgery(202, "Хирургическое отделение", doctor2);
            surgery.AddDoctor(doctor2);
            surgery.OperatingRooms = 3;
            surgery.Beds = new bool[] { true, true, true, false };

            Therapeutic therapeutic = new Therapeutic(203, "Терапевтическое отделение", doctor3);
            therapeutic.AddDoctor(doctor3);
            therapeutic.TherapyRooms = 5;
            therapeutic.Beds = new bool[] { true, false, true, true, true, false };

            hospital.Departments.Add(cardiology.DepartmentId);
            hospital.Departments.Add(surgery.DepartmentId);
            hospital.Departments.Add(therapeutic.DepartmentId);

            Console.WriteLine("Больница: " + hospital.Name);
            Console.WriteLine("Адрес: " + hospital.Address);
            Console.WriteLine("Количество отделений: " + hospital.Departments.Count);
            Console.WriteLine();

            Console.WriteLine("Кардиологическое отделение");
            Console.WriteLine("Доктор " + doctor1.FirstName + " " + doctor1.LastName + " (" + doctor1.Specialization + ")");
            Console.WriteLine("Количество пациентов: " + doctor1.GetPatientCount());
            Console.WriteLine("Первый пациент: " + patient1.ToString());
            Console.WriteLine("Свободных коек: " + cardiology.GetAvailableBeds());
            Console.WriteLine("Количество врачей: " + cardiology.Doctors.Count);
            Console.WriteLine();

            Console.WriteLine("Хирургическое отделение");
            Console.WriteLine("Доктор " + doctor2.FirstName + " " + doctor2.LastName + " (" + doctor2.Specialization + ")");
            Console.WriteLine("Количество пациентов: " + doctor2.GetPatientCount());
            Console.WriteLine("Первый пациент: " + patient2.ToString());
            Console.WriteLine("Свободных коек: " + surgery.GetAvailableBeds());
            Console.WriteLine("Операционных: " + surgery.GetAvailableOperatingRooms());
            Console.WriteLine();

            Console.WriteLine("Терапевтическое отделение");
            Console.WriteLine("Доктор " + doctor3.FirstName + " " + doctor3.LastName + " (" + doctor3.Specialization + ")");
            Console.WriteLine("Количество пациентов: " + doctor3.GetPatientCount());
            Console.WriteLine("Свободных коек: " + therapeutic.GetAvailableBeds());
            Console.WriteLine("Терапевтических кабинетов: " + therapeutic.GetAvailableTherapyRooms());
            Console.WriteLine();

            Console.Write("Для завершения нажмите любую клавишу");
            Console.ReadKey();
        }
    }
}