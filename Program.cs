/* 9.1
Опис: Ви отримали рядок, який містить ім’я та прізвище користувача. 
Ваша мета - перевірити, чи починається прізвище на ту ж літеру, що й ім’я. 
Якщо так, вивести повідомлення “Прізвище починається на ту ж літеру, що і ім’я”, 
інакше - “Прізвище не починається на ту ж літеру, що і ім’я”.
*/

Console.WriteLine("Enter your first name.");
string userFirstName = Console.ReadLine();

Console.WriteLine("Enter your second name.");
string userSecondName = Console.ReadLine();

string userFullName = string.Concat(userFirstName, " ", userSecondName);

string firstLetter1 = userFirstName[0].ToString();
string firstLetter2 = userSecondName.Substring(0, 1);

string result = firstLetter1.Equals(firstLetter2, StringComparison.OrdinalIgnoreCase)
    ? "Прізвище починається на ту ж літеру, що і ім’я"
    : "Прізвище не починається на ту ж літеру, що і ім’я";

Console.WriteLine(result);
