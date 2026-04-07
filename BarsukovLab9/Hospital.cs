namespace BarsukovLab9
{
    public class Hospital
    {
        private int hospitalId;
        private string name;
        private string address;
        private List<int> departments;

        public Hospital(int hospitalId)
        {
            this.hospitalId = hospitalId;
            this.departments = new List<int>();
        }

        public Hospital(int hospitalId, string name) : this(hospitalId)
        {
            this.name = name;
        }

        public Hospital(int hospitalId, string name, string address) : this(hospitalId, name)
        {
            this.address = address;
        }

        public int HospitalId
        {
            get { return hospitalId; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Address
        {
            get { return address; }
            set { address = value; }
        }

        public List<int> Departments
        {
            get { return departments; }
            set { departments = value; }
        }
    }
}