namespace BarsukovLab9
{
    public class Therapeutic
    {
        private int departmentId;
        private string name;
        private Doctor headOfDepartment;
        private List<Doctor> doctors;
        private bool[] beds;
        private int therapyRooms;

        public Therapeutic()
        {
            this.doctors = new List<Doctor>();
        }

        public Therapeutic(int departmentId) : this()
        {
            this.departmentId = departmentId;
        }

        public Therapeutic(int departmentId, string name) : this(departmentId)
        {
            this.name = name;
        }

        public Therapeutic(int departmentId, string name, Doctor headOfDepartment) : this(departmentId, name)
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

        public int TherapyRooms
        {
            get { return therapyRooms; }
            set { therapyRooms = value; }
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

        public int GetAvailableTherapyRooms()
        {
            return therapyRooms;
        }
    }
}