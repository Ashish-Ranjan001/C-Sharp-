using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Crud.Modals;

namespace Crud.DAL
{
    class InmemoryRegDEL
    {
        List<RegisterationModal> registerationModalslst = new List<RegisterationModal>
        {
            new() {UserName="Ashish Ranjan", Email="abc@gmail.com" , Password="qwert", Phone=1234567890 , DOB=Convert.ToDateTime("12-23-1002")},
            new() {UserName="Ranjan", Email="abcd@gmail.com" , Password="qwadert", Phone=34567890 , DOB=Convert.ToDateTime("12-23-1005")},

        };
        private object registrationModelslst;

        public List<RegisterationModal> getallUser()
        {
            return registerationModalslst;
        }

        public List<RegisterationModal> Search(string user)
        {
            var data = registerationModalslst.Where(x => x.UserName == user).ToList();
            return data;
        }

        public List<RegisterationModal> Delete(string users)
        {
            var data = registerationModalslst.Where(x => x.UserName == users).FirstOrDefault();
            if (data != null)
            {
                registerationModalslst.Remove(data);
            }
            else
            {
                Console.WriteLine("Not Found");
            }
            return registerationModalslst;
        }

        public List<RegisterationModal> Update(string ash)
        {
            var data = registerationModalslst.Where(x => x.UserName == ash).FirstOrDefault();
            if (data != null)
            {
                data.UserName = "Aseehees";
                data.Phone = 111111;
            }
            else
            {
                Console.WriteLine("Data Not Found");
            }
            return registerationModalslst;
        }

        public List<RegisterationModal> Add(string userName, string password, string emailId, int phone, DateTime dob)
        {
            var newUser = new RegisterationModal
            {
                UserName = userName,
                Password = password,
                Email = emailId,
                Phone = phone,
                DOB = dob
            };

            registerationModalslst.Add(newUser);
            return registerationModalslst;
        }
    }

}
