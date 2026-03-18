using System;

namespace StudentApp
{
    internal class clsStudent
    {
        public enum enGender { Male, Female }
        //public enum enMode { New, Update }

        public int ID { get; } // Immutable after creation
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public enGender Gender { get; set; }
        //public enMode Mode { get; set; }

        public clsStudent(int id)
        {
            ID = id; 
            //Mode = enMode.New;
        }

        //public string GenderText
        //{
        //    get
        //    {
        //        return Gender == enGender.Male ? "Male" : "Female";
        //    }
        //}

        public string GenderText => Gender.ToString();

        public void Print()
        {
            Console.WriteLine($"ID           : {ID}");
            Console.WriteLine($"Name         : {FirstName} {LastName}");
            Console.WriteLine($"Date of birth: {DateOfBirth}");
            Console.WriteLine($"Phone        : {Phone}");
            Console.WriteLine($"Email        : {Email}");
            Console.WriteLine($"Gender       : {GenderText}");
        }
    }
}
