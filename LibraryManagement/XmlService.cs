using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace LibraryManagement
{
	public class XmlService
	{
		private readonly string UsersXmlPath = "C:\\Users\\Yusuf\\source\\repos\\LibraryManagement\\LibraryManagement\\Users.xml";
		private readonly string BooksXmlPath = "C:\\Users\\Yusuf\\source\\repos\\LibraryManagement\\LibraryManagement\\Books.xml";

		public void AddUser(User user)
		{
			XDocument doc = XDocument.Load(UsersXmlPath);

			XElement newUser = new XElement("User", new XElement("Id", user.Id),
				new XElement("UserName",user.UserName),
				new XElement("Password",user.Password));


			doc.Element("Users").Add(newUser);
			doc.Save(UsersXmlPath);

		}
		public List<User> GetAllUsers()
		{
			List<User> users = new List<User>();

			XmlReader okuyucu = XmlReader.Create(UsersXmlPath);
			User user = new User();


			while (okuyucu.Read())
			{
				if (okuyucu.NodeType == XmlNodeType.Element)
				{
					if (okuyucu.Name == "Id")
					{
						user.Id = Convert.ToInt32(okuyucu.ReadElementContentAsString());
					}
					else if (okuyucu.Name == "UserName")
					{
						user.UserName = okuyucu.ReadElementContentAsString();
					}
					else if (okuyucu.Name == "Password")
					{
						user.Password = okuyucu.ReadElementContentAsString();
						users.Add(user);
						user = new User();
					}

				}
			}
			okuyucu.Close();	


			
			return users;

		}
		public void DeleteBook(int deletedBookId)
		{
			XDocument doc = XDocument.Load(BooksXmlPath);

			var bookElement = doc.Descendants("Book").FirstOrDefault(u => (int)u.Element("Id") == deletedBookId);

			bookElement?.Remove();
			doc.Save(BooksXmlPath);

		}

		public void AddBook(Book book)
		{
			XDocument doc = XDocument.Load(BooksXmlPath);

			XElement newBook = new XElement("Book", new XElement("Id", book.Id),
				new XElement("Name", book.Name),
				new XElement("Author", book.Author),
				new XElement("Type", book.Type));

			doc.Element("Books").Add(newBook);
			doc.Save(BooksXmlPath);
		}

		public List<Book> GetAllBooks()
		{
			List<Book> books = new List<Book>();

			XmlReader okuyucu = XmlReader.Create(BooksXmlPath);
			
			Book book = new Book();

			while (okuyucu.Read())
			{
				if (okuyucu.NodeType == XmlNodeType.Element)
				{
					if (okuyucu.Name == "Id")
					{
						book.Id = Convert.ToInt32(okuyucu.ReadElementContentAsString());
					}
					if (okuyucu.Name == "Name")
					{
						book.Name = okuyucu.ReadElementContentAsString();
					}
					if (okuyucu.Name == "Author")
					{
						book.Author = okuyucu.ReadElementContentAsString();
					}
					if (okuyucu.Name == "Type")
					{
						book.Type = okuyucu.ReadElementContentAsString();
						books.Add(book);
						book = new Book();
					}
				}
			}
			okuyucu.Close();

			return books;

		}

		public void UpdateBook(Book book)
		{
			DeleteBook(book.Id);
			AddBook(book);

		}





	}
}
