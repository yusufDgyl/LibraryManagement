using LibraryManagement;
using System.ComponentModel.Design;

int choice;
User user = new User();
XmlService xmlService = new XmlService();



while (true)
{
	Console.WriteLine("1- Giriş yap");
	Console.WriteLine("2- Kayıt Ol");
	try
	{
		choice = Convert.ToInt32(Console.ReadLine());
		if (choice == 1 || choice == 2)
		{
			break;
		}
		Console.WriteLine("Geçerli bir değer girin");
	}
	catch (Exception)
	{
		Console.WriteLine("Geçerli bir değer girin!");
	}
}

Console.Clear();



if (choice == 2) // kayıt ekranı
{
	while (true)
	{
		Console.WriteLine("Kullanıcı adı: ");
		user.UserName = Console.ReadLine();
		Console.WriteLine("Şifre: ");
		user.Password = Console.ReadLine();
		user.Id = xmlService.GetAllUsers().Count + 1;

		if (!user.IsUser(xmlService.GetAllUsers()))
		{
			xmlService.AddUser(user);
			break;
		}
		else
		{
			Console.WriteLine("Girdiğiniz kullanıcı adı kullanılmaktadır!");
		}
	}
	Console.Clear();
}
while (true) // giriş ekranı
{
	Console.WriteLine("Sisteme giriş");
	Console.WriteLine("-------------------------------------------------");
	Console.WriteLine("Kullanıcı Adınızı giriniz: ");
	user.UserName = Console.ReadLine();
	Console.WriteLine("Şifrenizi giriniz: ");
	user.Password = Console.ReadLine();


	if (user.UserValidation(xmlService.GetAllUsers()))
	{
		Console.WriteLine("Başarıyla giriş yaptınız!");
		break;
	}
	else
	{
		Console.WriteLine("Hatalı Giriş yaptınız!");
	}

}


while (true)
{
	int result;
	
	while (true)
	{
		Console.Clear();

		Console.WriteLine("1- Kitap Ekle");
		Console.WriteLine("2- Kitap Sil");
		Console.WriteLine("3- Kitap Güncelle");
		Console.WriteLine("4- Kitapları Listele");
		Console.WriteLine("5- Çıkış");

		try
		{
			result = Convert.ToInt32(Console.ReadLine());
			if (result == 1 || result == 2 || result == 3 || result == 4  || result == 5)
			{
				break;
			}
		}
		catch (Exception)
		{
			Console.WriteLine("Geçerli bi seçim yapınız!");
		}
		Console.WriteLine("Geçerli bir seçim giriniz!");
	}

	if (result == 1) // kitap ekleme
	{
		Book book = new Book();
		Console.Clear();
		Console.WriteLine("Kitap Adı: ");
		book.Name = Console.ReadLine();
		Console.WriteLine("Kitap Yazarı: ");
		book.Author = Console.ReadLine();
		Console.WriteLine("Kitap Türü: ");
		book.Type = Console.ReadLine();
		book.Id = xmlService.GetAllBooks().Count + 1;

		xmlService.AddBook(book);
		Console.WriteLine("Kitap Başarıyla Eklendi");

	}
	else if (result == 2) // kitap sil
	{
		int deletedBookId;
		Console.Clear();
		while (true)
		{
			foreach (Book b in xmlService.GetAllBooks())
			{
				Console.WriteLine(b.Id + "- " + b.Name + " | " + b.Author + " | " + b.Type);
				Console.WriteLine("");
			}
			Console.WriteLine("");
			Console.WriteLine("****************************************");
			Console.WriteLine("Silmek istediğiniz kitabın numarasını giriniz: ");

			try
			{
				deletedBookId = Convert.ToInt16(Console.ReadLine());
				if (deletedBookId <= xmlService.GetAllBooks().Count)
				{
					xmlService.DeleteBook(deletedBookId);
					Console.WriteLine("Kitap başarıyla Silindi!");
					break;
				}
				Console.WriteLine("Geçerli bir seçim yapınız!");
			}
			catch (Exception)
			{
				Console.WriteLine("Geçerli bir seçim yapınız!");
			}
			Console.Clear();

		}
	}
	else if (result == 3) // kitap güncelle
	{
		Book book = new Book();
		int updatedBookId;
		Console.Clear();
		while (true)
		{
			foreach (Book b in xmlService.GetAllBooks())
			{
				Console.WriteLine(b.Id + "- " + b.Name + " | " + b.Author + " | " + b.Type);
				Console.WriteLine("");
			}
			Console.WriteLine("");
			Console.WriteLine("****************************************");
			Console.WriteLine("Güncellemek istediğiniz kitabın numarasını giriniz: ");

			try
			{
				updatedBookId = Convert.ToInt16(Console.ReadLine());
				if (updatedBookId <= xmlService.GetAllBooks().Count)
				{
					book.Id = updatedBookId;
					Console.WriteLine("Kıtap Adı: ");
					book.Name = Console.ReadLine();
					Console.WriteLine("Kıtap Yazarı: ");
					book.Author = Console.ReadLine();
					Console.WriteLine("Kitap Türü: ");
					book.Type = Console.ReadLine();

					xmlService.UpdateBook(book);


					break;
				}
				Console.WriteLine("Geçerli bir seçim yapınız!");
			}
			catch (Exception)
			{
				Console.WriteLine("Geçerli bir seçim yapınız!");
			}
			Console.Clear();

		}
	}
	else if (result == 4) // kitapları listele
	{
		Console.Clear();
		while (true)
		{
			foreach (Book b in xmlService.GetAllBooks())
			{
				Console.WriteLine(b.Id + "- " + b.Name + " | " + b.Author + " | " + b.Type);
				Console.WriteLine("");
			}
			Console.WriteLine("****************************************");
			Console.WriteLine("Ana ekrana dönmek için bir tuşa basınız");
			Console.ReadLine();
			break;
		}		

	}
    else // çıkış
    {
		break;
    }




}


