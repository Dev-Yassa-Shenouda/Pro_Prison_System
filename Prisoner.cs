using System;

namespace PrisonManagementSystem
{
    public class Prisoner
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Crime { get; set; }
        public int SentenceYears { get; set; }
        public bool IsReleased { get; set; }
    }
}