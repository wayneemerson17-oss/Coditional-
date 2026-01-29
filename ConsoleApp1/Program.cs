// See https://aka.ms/new-console-template for more information
using System.ComponentModel.Design;
using System.Runtime.ConstrainedExecution;

Console.WriteLine("Please Enter your Membership Type - Gold, Silver, or Guest:");
string membership = Console.ReadLine();
if (membership == "Gold")
{
    Console.WriteLine("Welcome, Gold Member");
}
else if  (membership == "Silver")
{
    Console.WriteLine("Welcome, Silver Member!");
}
else
{
    Console.WriteLine("Welcome, Guest");
}
string message = membership == "Gold" ? "Welcome Gold Member!" :
    membership == "Silver" ?  "Welcome Silver Member" :
    "Welcome Guest";
    Console.WriteLine(message);

double discount = membership == "Gold" ? .20 :
    membership == "Silver" ? .10 :
    0.0; 
Console.WriteLine($" Your discount rate {discount:P2}");
double pre_discountPrice = 100.0;
    double final_price = pre_discountPrice *(1-discount);
Console.WriteLine($" The Final Price is :{final_price:F2}");