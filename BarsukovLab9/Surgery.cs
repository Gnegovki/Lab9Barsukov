using BarsukovLab9;
namespace BarsukovLab9
{
    public class Surgery
    {
        private int departmentId;
        private string name;
        private Doctor headOfDepartment;
        private List<Doctor> doctors;
        private bool[] beds;
        private int operatingRooms;

        public Surgery()
        {
            this.doctors = new List<Doctor>();
        }

        public Surgery(int departmentId) : this()
        {
            this.departmentId = departmentId;
        }

        public Surgery(int departmentId, string name) : this(departmentId)
        {
            this.name = name;
        }

        public Surgery(int departmentId, string name, Doctor headOfDepartment) : this(departmentId, name)
        {
            this.headOfDepartment = headOfDepartment;
        }

        public int DepartmentId
        {
            get { return departmentId; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public Doctor HeadOfDepartment
        {
            get { return headOfDepartment; }
            set { headOfDepartment = value; }
        }

        public List<Doctor> Doctors
        {
            get { return doctors; }
            set { doctors = value; }
        }

        public bool[] Beds
        {
            get { return beds; }
            set { beds = value; }
        }

        public int OperatingRooms
        {
            get { return operatingRooms; }
            set { operatingRooms = value; }
        }

        public void AddDoctor(Doctor doctor)
        {
            doctors.Add(doctor);
        }

        public bool RemoveDoctor(int doctorId)
        {
            for (int i = 0; i < doctors.Count; i++)
            {
                if (doctors[i].DoctorId == doctorId)
                {
                    doctors.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        public Doctor FindDoctor(int doctorId)
        {
            for (int i = 0; i < doctors.Count; i++)
            {
                if (doctors[i].DoctorId == doctorId)
                {
                    return doctors[i];
                }
            }
            return null;
        }

        public int GetAvailableBeds()
        {
            int available = 0;
            if (beds != null)
            {
                for (int i = 0; i < beds.Length; i++)
                {
                    if (beds[i] == true)
                    {
                        available++;
                    }
                }
            }
            return available;
        }

        public int GetAvailableOperatingRooms()
        {
            return operatingRooms;
        }
    }
}