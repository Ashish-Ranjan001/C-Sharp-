using Crud.DAL;
using Crud.Modals;

namespace Crud
{
    internal class Program
    {
        static void Main(string[] args)
        {
            InmemoryRegDEL inmemoryRegDEL = new InmemoryRegDEL();
            List<RegisterationModal> registerationModals = inmemoryRegDEL.getallUser();
            foreach (RegisterationModal registerationModal in registerationModals)
            {
                Console.WriteLine($"UserName={registerationModal.UserName}, Email={registerationModal.Email}, Phone={registerationModal.Phone}, Password={registerationModal.Password}, DOB={registerationModal.DOB}");
            }

            Console.WriteLine("Enter the UserName");
            string user = Console.ReadLine();
            registerationModals = inmemoryRegDEL.Search(user);
            foreach (RegisterationModal registerationModal in registerationModals)
            {
                Console.WriteLine($"UserName={registerationModal.UserName}, Email={registerationModal.Email}, Phone={registerationModal.Phone}, Password={registerationModal.Password}, DOB={registerationModal.DOB}");
            }

            Console.WriteLine("Enter the UserName for Deletion");
            string users = Console.ReadLine();
            registerationModals = inmemoryRegDEL.Delete(users);
            foreach (RegisterationModal registerationModal in registerationModals)
            {
                Console.WriteLine($"UserName={registerationModal.UserName}, Email={registerationModal.Email}, Phone={registerationModal.Phone}, Password={registerationModal.Password}, DOB={registerationModal.DOB}");
            }

            Console.WriteLine("Enter the UserName for Updation");
            string ash = Console.ReadLine();
            registerationModals = inmemoryRegDEL.Update(ash);
            foreach (RegisterationModal registerationModal in registerationModals)
            {
                Console.WriteLine($"UserName={registerationModal.UserName}, Email={registerationModal.Email}, Phone={registerationModal.Phone}, Password={registerationModal.Password}, DOB={registerationModal.DOB}");
            }

            Console.WriteLine("Enter details to add a new user:");
            Console.Write("Username: ");
            string newUserName = Console.ReadLine();
            Console.Write("Password: ");
            string newPassword = Console.ReadLine();
            Console.Write("Email: ");
            string newEmailId = Console.ReadLine();
            Console.Write("Phone: ");
            int newPhone = int.Parse(Console.ReadLine());
            Console.Write("DOB (yyyy-mm-dd): ");
            DateTime newDOB = DateTime.Parse(Console.ReadLine());

            registerationModals = inmemoryRegDEL.Add(newUserName, newPassword, newEmailId, newPhone, newDOB);
            Console.WriteLine("User added successfully!");

            foreach (RegisterationModal registerationModal in registerationModals)
            {
                Console.WriteLine($"UserName={registerationModal.UserName}, Email={registerationModal.Email}, Phone={registerationModal.Phone}, Password={registerationModal.Password}, DOB={registerationModal.DOB}");
            }

        }
    }
}

//namespace gmail
//{
//    class regi
//    {
//        public void showreg()
//        {
//            Console.WriteLine("dfghjkl");
//        }
//    }
//    class login
//    {
//        public void showlog()
//        {
//            Console.WriteLine("login");
//        }
//    }
//    namespace account
//    {
//        class changepass
//        {
//            public void showchangepass()
//            {
//                Console.WriteLine("change pass");
//            }
//        }
//    }

