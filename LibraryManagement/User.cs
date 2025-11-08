using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement
{
	public class User
	{
		public int Id { get; set; }
        public string? UserName { get; set; }
		public string? Password { get; set; }

		public bool IsUser(List<User> users)
		{
			foreach (User u in users)
			{
				if (u.UserName.Equals(UserName))
				{
					return true;
				}
			}
			return false;
		}

		public bool UserValidation(List<User> users)
		{
			foreach (User u in users) {
				if (u.UserName.Equals(UserName))
				{
					if (u.Password.Equals(Password)){
						return true;
					}
				}

		 }
			return false;
		}

	}
}
